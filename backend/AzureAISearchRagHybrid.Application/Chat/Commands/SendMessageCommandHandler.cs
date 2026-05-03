using AzureAISearchRagHybrid.Application.Chat.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Chat.Commands;

/// <summary>
/// Handler polecenia <see cref="SendMessageCommand"/> realizujący wzorzec RAG (Retrieval-Augmented Generation)
/// w architekturze vertical slice.
/// <para>
/// Odpowiedzialności:
/// <list type="number">
///   <item>Weryfikacja tożsamości zalogowanego użytkownika.</item>
///   <item>Pobranie konwersacji wraz z historią wiadomości.</item>
///   <item>Sprawdzenie, czy zalogowany użytkownik jest właścicielem konwersacji.</item>
///   <item>Załadowanie domyślnych ustawień RAG oraz szablonu promptu.</item>
///   <item>Wywołanie orkiestratora RAG (<see cref="IRagOrchestrator"/>), który przeszukuje indeks
///       Azure AI Search i generuje odpowiedź modelu językowego.</item>
///   <item>Atomiczne zapisanie wiadomości użytkownika i asystenta (wraz ze źródłami) do bazy danych.</item>
///   <item>Zwrócenie odpowiedzi w obiekcie <see cref="SendMessageResponse"/>.</item>
/// </list>
/// </para>
/// </summary>
public sealed class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, Result<SendMessageResponse>>
{
	/// <summary>Repozytorium konwersacji — odczyt, zapis oraz obsługa transakcji.</summary>
	private readonly IConversationRepository _conversations;

	/// <summary>Repozytorium ustawień RAG (liczba wyników, progi oceny, tryb wyszukiwania itp.).</summary>
	private readonly IRagSettingsRepository _ragSettings;

	/// <summary>Repozytorium szablonów promptu systemu przekazywanych do modelu językowego.</summary>
	private readonly IPromptTemplateRepository _promptTemplates;

	/// <summary>Orkiestrator RAG — koordynuje wyszukiwanie w Azure AI Search i wywołanie LLM.</summary>
	private readonly IRagOrchestrator _ragOrchestrator;

	/// <summary>Serwis dostarczający dane zalogowanego użytkownika (ID, e-mail, stan uwierzytelnienia).</summary>
	private readonly ICurrentUserService _currentUser;

	/// <summary>Lokalizator komunikatów błędów.</summary>
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	/// <summary>
	/// Inicjalizuje handler, wstrzykując wszystkie wymagane zależności.
	/// </summary>
	/// <param name="conversations">Repozytorium konwersacji.</param>
	/// <param name="ragSettings">Repozytorium ustawień RAG.</param>
	/// <param name="promptTemplates">Repozytorium szablonów promptu.</param>
	/// <param name="ragOrchestrator">Orkiestrator RAG.</param>
	/// <param name="currentUser">Serwis bieżącego użytkownika.</param>
	/// <param name="localizer">Lokalizator komunikatów błędów.</param>
	public SendMessageCommandHandler(
		IConversationRepository conversations,
		IRagSettingsRepository ragSettings,
		IPromptTemplateRepository promptTemplates,
		IRagOrchestrator ragOrchestrator,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_conversations = conversations;
		_ragSettings = ragSettings;
		_promptTemplates = promptTemplates;
		_ragOrchestrator = ragOrchestrator;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	/// <summary>
	/// Główna metoda obsługi polecenia wysłania wiadomości.
	/// Przeprowadza pełny cykl RAG: weryfikacja → pobranie danych → wyszukiwanie → generowanie → zapis.
	/// </summary>
	/// <param name="request">Polecenie zawierające ID konwersacji, treść pytania i opcjonalny filtr wyszukiwania.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z <see cref="SendMessageResponse"/> w przypadku sukcesu,
	/// lub odpowiedni błąd (<c>Unauthorized</c>, <c>NotFound</c>, <c>Forbidden</c>) w przypadku niepowodzenia.
	/// </returns>
	public async Task<Result<SendMessageResponse>> Handle(
		SendMessageCommand request,
		CancellationToken cancellationToken)
	{
		// 1. Weryfikacja uwierzytelnienia — odrzucamy niezalogowanych użytkowników
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
		{
			return Result.Failure<SendMessageResponse>(Error.Unauthorized);
		}

		var userId = _currentUser.UserId.Value;

		// 2. Pobranie konwersacji z pełną historią wiadomości (eager loading)
		var conversation = await _conversations.GetWithMessagesAsync(
			request.ConversationId, cancellationToken);

		// Konwersacja musi istnieć i nie być oznaczona jako usunięta (soft delete)
		if (conversation is null || conversation.IsDeleted)
		{
			return Result.Failure<SendMessageResponse>(
				Error.NotFound(nameof(Conversation), request.ConversationId));
		}

		// 3. Weryfikacja właściciela — użytkownik może odczytywać tylko własne konwersacje
		if (conversation.UserId != userId)
		{
			return Result.Failure<SendMessageResponse>(Error.Forbidden);
		}

		// 4. Załadowanie domyślnych ustawień RAG (np. liczba wyników, wagi wyszukiwania hybrydowego)
		var ragSettings = await _ragSettings.GetDefaultAsync(cancellationToken);
		if (ragSettings is null)
		{
			return Result.Failure<SendMessageResponse>(
				Error.NotFound(nameof(RagSetting), 0));
		}

		// 5. Załadowanie domyślnego szablonu promptu systemowego dla modelu językowego
		var promptTemplate = await _promptTemplates.GetDefaultAsync(cancellationToken);
		if (promptTemplate is null)
		{
			return Result.Failure<SendMessageResponse>(
				Error.NotFound(nameof(PromptTemplate), 0));
		}

		// 6. Zbudowanie historii konwersacji — pomijamy wiadomości systemowe,
		//    sortujemy chronologicznie i mapujemy na model domenowy ChatMessage
		var history = conversation.ConversationMessages
			.Where(m => m.Role != (int)MessageRole.System)
			.OrderBy(m => m.CreatedAt)
			.Select(m => new ChatMessage((MessageRole)m.Role, m.Content))
			.ToList();

		// 7. Zbudowanie żądania RAG przekazywanego do orkiestratora
		var ragRequest = new RagRequest
		{
			ConversationId = request.ConversationId,
			UserId = userId,
			Question = request.Question,
			ConversationHistory = history,
			RagSettings = ragSettings,
			PromptTemplate = promptTemplate,
			SearchFilter = request.SearchFilter   // opcjonalny filtr OData dla Azure AI Search
		};

		// 8. Wywołanie orkiestratora RAG:
		//    - wyszukiwanie hybrydowe (wektorowe + pełnotekstowe) w Azure AI Search
		//    - zbudowanie promptu z kontekstem
		//    - wygenerowanie odpowiedzi przez model językowy (Azure OpenAI)
		var ragResult = await _ragOrchestrator.ProcessQuestionAsync(ragRequest, cancellationToken);

		if (ragResult.IsFailure)
		{
			return Result.Failure<SendMessageResponse>(ragResult.Error);
		}

		var ragResponse = ragResult.Value;
		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		// 9. Przygotowanie encji wiadomości użytkownika do zapisu
		var userMessage = new ConversationMessage
		{
			ConversationId = request.ConversationId,
			Role = (int)MessageRole.User,
			Content = request.Question,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		// 10. Przygotowanie encji wiadomości asystenta wraz z metadanymi (tokeny, czas przetwarzania)
		//     AddTicks(1) gwarantuje unikalność CreatedAt względem wiadomości użytkownika
		var assistantMessage = new ConversationMessage
		{
			ConversationId = request.ConversationId,
			Role = (int)MessageRole.Assistant,
			Content = ragResponse.Answer,
			TokensUsed = ragResponse.TokensUsed,
			ProcessingTimeMs = ragResponse.ProcessingTimeMs,
			CreatedAt = now.AddTicks(1),
			CreatedBy = "assistant"
		};

		// 11. Dołączenie źródeł (dokumentów z Azure AI Search) do wiadomości asystenta.
		//     Excerpt jest przycinany do 2000 znaków, aby nie przekroczyć limitu kolumny w bazie.
		foreach (var source in ragResponse.Sources)
		{
			assistantMessage.MessageSources.Add(new MessageSource
			{
				Title = source.Title,
				Excerpt = source.Content.Length > 2000
					? source.Content[..2000]
					: source.Content,
				Score = (decimal)(source.Score ?? 0),
				SourceType = source.SourceType ?? "azure-search",
				CreatedAt = now,
				CreatedBy = "system"
			});
		}

		// 12. Atomiczny zapis wszystkich zmian w jednej transakcji bazodanowej.
		//     ExecuteInTransactionAsync używa wewnętrznie CreateExecutionStrategy(),
		//     co zapewnia poprawną współpracę z SqlServerRetryingExecutionStrategy
		//     (strategia ponawiania prób wymagana przez Azure SQL / resilient connections).
		await _conversations.ExecuteInTransactionAsync(async ct =>
		{
			conversation.ConversationMessages.Add(userMessage);
			conversation.ConversationMessages.Add(assistantMessage);
			conversation.ModifiedAt = now;
			conversation.ModifiedBy = userEmail;

			await _conversations.UpdateAsync(conversation, ct);
		}, cancellationToken);

		// 13. Zbudowanie odpowiedzi DTO — mapowanie źródeł na obiekty transferowe
		//     i skompletowanie wszystkich pól wymaganych przez klienta API
		var sourceDtos = ragResponse.Sources
			.Select(MessageSourceDto.FromSearchDocument)
			.ToList();

		var response = new SendMessageResponse
		{
			ConversationId = request.ConversationId,
			UserMessageId = userMessage.Id,
			AssistantMessageId = assistantMessage.Id,
			Answer = ragResponse.Answer,
			Sources = sourceDtos,
			TokensUsed = ragResponse.TokensUsed,
			ProcessingTimeMs = ragResponse.ProcessingTimeMs,
			ModelId = ragResponse.ModelId,
			FinishReason = ragResponse.FinishReason
		};

		return Result.Success(response);
	}
}
