namespace AzureAISearchRagHybrid.Application.Conversations.DTOs;

/// <summary>
/// DTO listy konwersacji – skrócona reprezentacja konwersacji bez historii wiadomości.
/// </summary>
public sealed class ConversationDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string? ModelName { get; set; }
	public int MessageCount { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? ModifiedAt { get; set; }
}
