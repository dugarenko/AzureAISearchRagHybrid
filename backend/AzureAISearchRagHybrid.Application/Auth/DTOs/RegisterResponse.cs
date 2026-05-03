namespace AzureAISearchRagHybrid.Application.Auth.DTOs;

/// <summary>
/// Odpowiedź zwracana po pomyślnej rejestracji nowego konta użytkownika.
/// </summary>
public sealed class RegisterResponse
{
	public string Email { get; set; } = string.Empty;
	public string Message { get; set; } = string.Empty;
}
