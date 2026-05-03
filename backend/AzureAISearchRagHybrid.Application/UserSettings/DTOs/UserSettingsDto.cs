namespace AzureAISearchRagHybrid.Application.UserSettings.DTOs;

/// <summary>
/// DTO ustawień użytkownika.
/// </summary>
public record UserSettingsDto
{
	public int Id { get; init; }
	public int UserId { get; init; }
	public string? DefaultConversationTitle { get; init; }
	public int MaxMessagesInView { get; init; }
}
