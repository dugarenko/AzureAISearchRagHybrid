using Azure.AI.OpenAI;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using OAIChat = global::OpenAI.Chat;

namespace AzureAISearchRagHybrid.Infrastructure.OpenAI;

/// <summary>
/// Implementacja serwisu uzupełniania czatu oparta o Azure OpenAI Chat Completions API.
/// <para>
/// Odpowiedzialności:
/// <list type="number">
///   <item>Wywoływanie modelu językowego z listą wiadomości konwersacji (<see cref="CompleteAsync"/>).</item>
///   <item>Mapowanie wiadomości z modelu domenowego na typy OpenAI SDK.</item>
///   <item>Obsługa błędów zewnętrznego API z pełnym logowaniem i zwrotem <see cref="Result{T}"/> zamiast wyjątków.</item>
/// </list>
/// </para>
/// </summary>
public class AzureOpenAIChatService : IChatCompletionService
{
	private readonly AzureOpenAIClient _client;
	private readonly ILogger<AzureOpenAIChatService> _logger;
	private readonly IStringLocalizer<ErrorMessages> _errLocalizer;
	private readonly ILogLocalizationService _logLocalization;

	/// <summary>
	/// Inicjalizuje serwis uzupełniania czatu, wstrzykując wszystkie wymagane zależności.
	/// </summary>
	public AzureOpenAIChatService(
		AzureOpenAIClient client,
		ILogger<AzureOpenAIChatService> logger,
		IStringLocalizer<ErrorMessages> errLocalizer,
		ILogLocalizationService logLocalization)
	{
		_client = client;
		_logger = logger;
		_errLocalizer = errLocalizer;
		_logLocalization = logLocalization;
	}

	/// <summary>Identyfikator domyślnego modelu — pusta wartość, deployment jest przekazywany per-żądanie.</summary>
	public string DefaultModelId => string.Empty;

	/// <summary>
	/// Wywołuje model językowy Azure OpenAI i zwraca wygenerowane uzupełnienie czatu.
	/// </summary>
	/// <param name="messages">Lista wiadomości konwersacji (system, użytkownik, asystent).</param>
	/// <param name="model">Nazwa deployment modelu Azure OpenAI (wymagana).</param>
	/// <param name="temperature">Opcjonalna temperatura generowania (0.0–2.0).</param>
	/// <param name="maxTokens">Opcjonalna maksymalna liczba tokenów wyjściowych (nieobsługiwana — zob. komentarz w kodzie).</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z <see cref="ChatCompletionResult"/> zawierającym treść odpowiedzi,
	/// statystyki tokenów i powód zakończenia, lub błąd w przypadku awarii API.
	/// </returns>
	public async Task<Result<ChatCompletionResult>> CompleteAsync(
		IReadOnlyList<ChatMessage> messages,
		string? model = null,
		decimal? temperature = null,
		int? maxTokens = null,
		CancellationToken cancellationToken = default)
	{
		var deploymentName = model ?? throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Chat_DeploymentNameRequired)]);

		try
		{
			var chatMessages = messages.Select(ToOpenAIMessage).ToList();

			var chatClient = _client.GetChatClient(deploymentName);

			var options = new OAIChat.ChatCompletionOptions();
			if (temperature.HasValue)
				options.Temperature = (float)temperature.Value;
			// MaxOutputTokenCount maps to `max_tokens` in Azure.AI.OpenAI 2.x wire format
			// but newer model deployments (gpt-4o, gpt-4o-mini) require `max_completion_tokens`.
			// Until the SDK resolves this, we skip the parameter — the model's own default is sufficient.
			// if (maxTokens.HasValue)
			//     options.MaxOutputTokenCount = maxTokens.Value;

			_logger.LogDebug(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Chat_CallingCompletion)],
				messages.Count, deploymentName);

			var response = await chatClient.CompleteChatAsync(chatMessages, options, cancellationToken);
			var completion = response.Value;

			var content = completion.Content.Count > 0 ? completion.Content[0].Text : string.Empty;
			var totalTokens = completion.Usage?.TotalTokenCount ?? 0;
			var promptTokens = completion.Usage?.InputTokenCount ?? 0;
			var completionTokens = completion.Usage?.OutputTokenCount ?? 0;

			_logger.LogInformation(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Chat_Completed)],
				deploymentName, promptTokens, completionTokens, totalTokens);

			return Result<ChatCompletionResult>.Success(new ChatCompletionResult
			{
				Content = content,
				TokensUsed = totalTokens,
				PromptTokens = promptTokens,
				CompletionTokens = completionTokens,
				FinishReason = completion.FinishReason.ToString(),
				ModelId = deploymentName
			});
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Chat_Failed)], deploymentName);
			return Result.Failure<ChatCompletionResult>(
				Error.ExternalServiceError("OpenAI.ChatCompletion", ex.Message));
		}
	}

	/// <summary>Konwertuje wiadomość domenową na odpowiedni typ wiadomości OpenAI SDK.</summary>
	private static OAIChat.ChatMessage ToOpenAIMessage(ChatMessage message)
	{
		return message.Role switch
		{
			MessageRole.System => new OAIChat.SystemChatMessage(message.Content),
			MessageRole.Assistant => new OAIChat.AssistantChatMessage(message.Content),
			_ => new OAIChat.UserChatMessage(message.Content)
		};
	}
}
