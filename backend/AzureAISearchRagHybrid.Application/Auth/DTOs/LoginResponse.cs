namespace AzureAISearchRagHybrid.Application.Auth.DTOs;

/// <summary>
/// Odpowiedź zwracana po pomyślnym zalogowaniu użytkownika.
/// Zawiera tokeny JWT, dane użytkownika oraz przypisane role.
/// </summary>
public sealed class LoginResponse
{
	public string AccessToken { get; set; } = string.Empty;
	public string RefreshToken { get; set; } = string.Empty;
	public string TokenType { get; set; } = "Bearer";
	public int ExpiresIn { get; set; }
	public int UserId { get; set; }
	public string Email { get; set; } = string.Empty;
	public string FullName { get; set; } = string.Empty;
	public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
