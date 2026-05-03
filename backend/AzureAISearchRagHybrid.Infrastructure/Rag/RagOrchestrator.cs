using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace AzureAISearchRagHybrid.Infrastructure.Rag;

/// <summary>
/// Orkiestrator procesu RAG (Retrieval-Augmented Generation).
/// <para>
/// Koordynuje cały pipeline wzbogaconego generowania odpowiedzi:
/// <list type="number">
///   <item>Walidację ustawień RAG pobranych z bazy danych.</item>
///   <item>Generowanie embeddingu wektorowego dla pytania użytkownika.</item>
///   <item>Hybrydowe wyszukiwanie dokumentów w Azure AI Search
///       (wyszukiwanie wektorowe + pełnotekstowe BM25).</item>
///   <item>Zbudowanie promptu systemowego z kontekstem znalezionych dokumentów
///       oraz historią konwersacji.</item>
///   <item>Wywołanie modelu językowego (Azure OpenAI) i zwrócenie wygenerowanej odpowiedzi.</item>
/// </list>
/// </para>
/// </summary>
public class RagOrchestrator : IRagOrchestrator
{
	/// <summary>Serwis generujący embeddingi wektorowe dla tekstu (Azure OpenAI Embeddings).</summary>
	private readonly IEmbeddingService _embeddingService;

	/// <summary>Serwis wyszukiwania hybrydowego w Azure AI Search.</summary>
	private readonly ISearchService _searchService;

	/// <summary>Budowniczy promptu — scala prompt systemowy, kontekst dokumentów i historię konwersacji.</summary>
	private readonly IPromptBuilder _promptBuilder;

	/// <summary>Serwis uzupełniania czatu — wywołuje model językowy (Azure OpenAI Chat Completions).</summary>
	private readonly IChatCompletionService _chatService;

	/// <summary>Logger strukturalny dla klasy orkiestratora.</summary>
	private readonly ILogger<RagOrchestrator> _logger;

	/// <summary>Serwis lokalizacji logów — umożliwia logowanie komunikatów w języku skonfigurowanym dla środowiska.</summary>
	private readonly ILogLocalizationService _logLocalization;

	/// <summary>
	/// Inicjalizuje orkiestrator RAG, wstrzykując wszystkie wymagane zależności.
	/// </summary>
	/// <param name="embeddingService">Serwis embeddingów wektorowych.</param>
	/// <param name="searchService">Serwis wyszukiwania hybrydowego.</param>
	/// <param name="promptBuilder">Budowniczy promptu RAG.</param>
	/// <param name="chatService">Serwis uzupełniania czatu (LLM).</param>
	/// <param name="logger">Logger strukturalny.</param>
	/// <param name="logLocalization">Serwis lokalizacji komunikatów logów.</param>
	public RagOrchestrator(
		IEmbeddingService embeddingService,
		ISearchService searchService,
		IPromptBuilder promptBuilder,
		IChatCompletionService chatService,
		ILogger<RagOrchestrator> logger,
		ILogLocalizationService logLocalization)
	{
		_embeddingService = embeddingService;
		_searchService = searchService;
		_promptBuilder = promptBuilder;
		_chatService = chatService;
		_logger = logger;
		_logLocalization = logLocalization;
	}

	/// <summary>
	/// Przetwarza pytanie użytkownika zgodnie z wzorcem RAG i zwraca wygenerowaną odpowiedź.
	/// </summary>
	/// <param name="request">
	/// Żądanie RAG zawierające pytanie, historię konwersacji, ustawienia RAG,
	/// szablon promptu oraz opcjonalny filtr OData dla Azure AI Search.
	/// </param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z <see cref="RagResponse"/> w przypadku sukcesu — zawiera odpowiedź modelu,
	/// listę źródłowych dokumentów, liczbę użytych tokenów, czas przetwarzania i powód zakończenia generowania.
	/// W przypadku niepowodzenia zwraca odpowiedni błąd (<c>NotFound</c> dla brakujących ustawień
	/// lub błędy z serwisów zewnętrznych).
	/// </returns>
	public async Task<Result<RagResponse>> ProcessQuestionAsync(
		RagRequest request,
		CancellationToken cancellationToken = default)
	{
		var sw = Stopwatch.StartNew();

		// 1. Walidacja ustawień RAG — wszystkie wartości konfiguracyjne muszą być dostępne z bazy danych.
		//    Brak któregokolwiek z ustawień kończy przetwarzanie z błędem NotFound.
		var settings = request.RagSettings;

		if (settings is null)
			return Result.Failure<RagResponse>(Error.NotFound("RagSettings", "default"));

		if (settings.SearchIndex is null)
			return Result.Failure<RagResponse>(Error.NotFound("SearchIndex", "RagSettings.SearchIndex"));

		if (settings.ChatModel is null)
			return Result.Failure<RagResponse>(Error.NotFound("AiModel", "RagSettings.ChatModel"));

		if (settings.EmbeddingModel is null)
			return Result.Failure<RagResponse>(Error.NotFound("AiModel", "RagSettings.EmbeddingModel"));

		// Lokalne zmienne dla czytelności — unikamy wielokrotnego dostępu przez właściwości
		var indexName = settings.SearchIndex.Name;
		var topK = settings.TopK;
		var chatModel = settings.ChatModel.Name;
		var embeddingModel = settings.EmbeddingModel.Name;
		var temperature = settings.Temperature;
		var maxTokens = settings.MaxTokens;

		// 2. Generowanie embeddingu wektorowego pytania przy użyciu modelu skonfigurowanego w bazie.
		//    Embedding jest niezbędny do wyszukiwania semantycznego (wyszukiwanie wektorowe).
		var embeddingResult = await _embeddingService.GenerateEmbeddingAsync(
			request.Question, embeddingModel, cancellationToken);
		if (embeddingResult.IsFailure)
			return Result.Failure<RagResponse>(embeddingResult.Error);

		// Walidacja szablonu promptu — SystemPrompt definiuje zachowanie i reguły modelu językowego
		if (request.PromptTemplate?.SystemPrompt is null)
			return Result.Failure<RagResponse>(Error.NotFound("PromptTemplate", "SystemPrompt"));

		var systemPrompt = request.PromptTemplate.SystemPrompt;

		// 3. Wyszukiwanie hybrydowe w Azure AI Search:
		//    - wyszukiwanie wektorowe (Approximate Nearest Neighbor na embeddingach)
		//    - wyszukiwanie pełnotekstowe (BM25)
		//    - wyniki łączone przez algorytm Reciprocal Rank Fusion (RRF)
		//    Opcjonalny filtr OData pozwala zawęzić wyniki do konkretnego podzbioru dokumentów.
		var filter = request.SearchFilter;
		var searchResult = await _searchService.HybridSearchAsync(
			request.Question,
			embeddingResult.Value,
			indexName,
			topK,
			filter,
			cancellationToken);

		if (searchResult.IsFailure)
			return Result.Failure<RagResponse>(searchResult.Error);

		var sources = searchResult.Value;

		// Logowanie liczby znalezionych źródeł — przydatne przy diagnozowaniu jakości wyszukiwania
		_logger.LogInformation(
			(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Rag_SourcesFound)],
			sources.Count, request.ConversationId);

		// 4. Budowanie promptu RAG:
		//    - prompt systemowy (reguły zachowania modelu)
		//    - kontekst z treścią znalezionych dokumentów (grounding)
		//    - historia wcześniejszych wiadomości w konwersacji
		//    - aktualne pytanie użytkownika
		var messages = _promptBuilder.BuildRagPrompt(
			systemPrompt,
			request.Question,
			sources,
			request.ConversationHistory);

		// 5. Wywołanie modelu językowego (Azure OpenAI Chat Completions).
		//    Parametry temperature i maxTokens kontrolują kreatywność i długość odpowiedzi.
		var chatResult = await _chatService.CompleteAsync(
			messages,
			chatModel,
			temperature,
			maxTokens,
			cancellationToken);

		if (chatResult.IsFailure)
			return Result.Failure<RagResponse>(chatResult.Error);

		sw.Stop();

		// Zwracamy pełną odpowiedź wraz z metadanymi potrzebnymi do audytu i wyświetlenia w UI
		return Result<RagResponse>.Success(new RagResponse
		{
			Answer = chatResult.Value.Content,
			Sources = sources,
			TokensUsed = chatResult.Value.TokensUsed,
			ProcessingTimeMs = (int)sw.ElapsedMilliseconds,
			SearchedDocumentsCount = sources.Count,
			FinishReason = chatResult.Value.FinishReason,
			ModelId = chatResult.Value.ModelId
		});
	}
}
