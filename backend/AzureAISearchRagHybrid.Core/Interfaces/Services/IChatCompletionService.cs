using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Abstrakcja nad Azure OpenAI Chat Completions API.
/// </summary>
public interface IChatCompletionService
{
	/// <summary>
	/// Wysyła konwersację do endpointu uzupełniania czatu i zwraca odpowiedź modelu.
	/// </summary>
	/// <param name="messages">Uporządkowana lista wiadomości tworzących konwersację (tury: system, user, assistant).</param>
	/// <param name="model">Opcjonalne przesłonięcie wdrożenia modelu. Gdy null, używana jest skonfigurowana wartość domyślna.</param>
	/// <param name="temperature">Opcjonalne przesłonięcie temperatury próbkowania (0.0–2.0).</param>
	/// <param name="maxTokens">Opcjonalne przesłonięcie maksymalnej liczby tokenów odpowiedzi.</param>
	/// <param name="cancellationToken">Token anulowania.</param>
	Task<Result<ChatCompletionResult>> CompleteAsync(
		IReadOnlyList<ChatMessage> messages,
		string? model = null,
		decimal? temperature = null,
		int? maxTokens = null,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Nazwa domyślnego wdrożenia modelu czatu.
	/// </summary>
	string DefaultModelId { get; }
}
