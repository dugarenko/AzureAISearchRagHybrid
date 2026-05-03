using AzureAISearchRagHybrid.Application.Chat.DTOs;
using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Application.Conversations.DTOs;

/// <summary>
/// DTO pojedynczej wiadomości w konwersacji (rola, treść, źródła).
/// </summary>
public sealed class ConversationMessageDto
{
	public int Id { get; set; }
	public MessageRole Role { get; set; }
	public string Content { get; set; } = string.Empty;
	public int? TokensUsed { get; set; }
	public int? ProcessingTimeMs { get; set; }
	public DateTime CreatedAt { get; set; }
	public IReadOnlyList<MessageSourceDto> Sources { get; set; } = Array.Empty<MessageSourceDto>();
}

/// <summary>
/// Szczegółowe DTO konwersacji zawierające pełną historię wiadomości.
/// </summary>
public sealed class ConversationDetailDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string? ModelName { get; set; }
	public string? SystemPromptOverride { get; set; }
	public IReadOnlyList<ConversationMessageDto> Messages { get; set; } = Array.Empty<ConversationMessageDto>();
	public DateTime CreatedAt { get; set; }
	public DateTime? ModifiedAt { get; set; }
}
