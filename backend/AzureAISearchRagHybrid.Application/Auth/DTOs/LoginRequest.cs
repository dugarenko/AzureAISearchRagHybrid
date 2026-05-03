namespace AzureAISearchRagHybrid.Application.Auth.DTOs;

/// <summary>
/// Dane żądania logowania przesyłane przez klienta API.
/// </summary>
public sealed class LoginRequest
{
	public string Email { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
}
