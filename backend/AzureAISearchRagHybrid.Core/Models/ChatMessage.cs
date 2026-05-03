using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Reprezentuje pojedynczą wiadomość w żądaniu/odpowiedzi uzupełniania czatu.
/// </summary>
public class ChatMessage
{
	/// <summary>Rola nadawcy wiadomości.</summary>
	public MessageRole Role { get; set; }

	/// <summary>
	/// Tekstowa treść wiadomości.
	/// </summary>
	public string Content { get; set; } = string.Empty;

	/// <summary>
	/// Opcjonalna nazwa wyświetlana autora wiadomości.
	/// </summary>
	public string? Name { get; set; }

	public ChatMessage() { }

	public ChatMessage(MessageRole role, string content)
	{
		Role = role;
		Content = content;
	}

	/// <summary>
	/// Tworzy wiadomość systemową.
	/// </summary>
	public static ChatMessage System(string content) => new(MessageRole.System, content);

	/// <summary>
	/// Tworzy wiadomość użytkownika.
	/// </summary>
	public static ChatMessage User(string content) => new(MessageRole.User, content);

	/// <summary>
	/// Tworzy wiadomość asystenta.
	/// </summary>
	public static ChatMessage Assistant(string content) => new(MessageRole.Assistant, content);

	public override string ToString() => $"[{Role}] {Content}";
}

/// <summary>
/// Wynik zwrócony przez <see cref="AzureAISearchRagHybrid.Core.Interfaces.Services.IChatCompletionService"/>.
/// </summary>
public class ChatCompletionResult
{
	/// <summary>
	/// Wygenerowana treść tekstowa modelu.
	/// </summary>
	public string Content { get; set; } = string.Empty;

	/// <summary>
	/// Łączna liczba tokenów zużytych przez żądanie (prompt + odpowiedź).
	/// </summary>
	public int TokensUsed { get; set; }

	/// <summary>
	/// The reason the model stopped generating tokens (e.g. "stop", "length", "content_filter").
	/// </summary>
	public string? FinishReason { get; set; }

	/// <summary>
	/// Model deployment name that produced this completion.
	/// </summary>
	public string? ModelId { get; set; }

	/// <summary>
	/// Prompt tokens consumed.
	/// </summary>
	public int PromptTokens { get; set; }

	/// <summary>
	/// Completion tokens generated.
	/// </summary>
	public int CompletionTokens { get; set; }
}
