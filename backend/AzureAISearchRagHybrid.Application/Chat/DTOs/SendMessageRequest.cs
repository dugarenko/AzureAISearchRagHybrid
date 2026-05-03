namespace AzureAISearchRagHybrid.Application.Chat.DTOs;

/// <summary>
/// Dane żądania wysłania wiadomości przez klienta API.
/// </summary>
public sealed class SendMessageRequest
{
	public string Question { get; set; } = string.Empty;
	public string? SearchFilter { get; set; }
}
