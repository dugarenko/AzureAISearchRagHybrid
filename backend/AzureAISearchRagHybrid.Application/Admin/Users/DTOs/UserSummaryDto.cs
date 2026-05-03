namespace AzureAISearchRagHybrid.Application.Admin.Users.DTOs;

/// <summary>
/// Skrócone DTO użytkownika na potrzeby list w panelu administracyjnym.
/// </summary>
public sealed class UserSummaryDto
{
	public int Id { get; init; }
	public string Email { get; init; } = string.Empty;
	public string FirstName { get; init; } = string.Empty;
	public string LastName { get; init; } = string.Empty;
	public bool IsActive { get; init; }
	public bool IsBlocked { get; init; }
	public DateTime CreatedAt { get; init; }
	public IReadOnlyList<string> Roles { get; init; } = [];
}
