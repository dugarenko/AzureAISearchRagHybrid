namespace AzureAISearchRagHybrid.Application.Conversations.DTOs;

/// <summary>
/// Dane żądania tworzenia nowej konwersacji przesyłane przez klienta API.
/// </summary>
public sealed class CreateConversationRequest
{
	public string? Title { get; set; }
	public string? SystemPromptOverride { get; set; }
}
