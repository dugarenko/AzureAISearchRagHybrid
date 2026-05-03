namespace AzureAISearchRagHybrid.Application.Auth.DTOs;

/// <summary>
/// Żądanie odświeżenia pary tokenów.
/// </summary>
public sealed class RefreshTokenRequest
{
	public string RefreshToken { get; set; } = string.Empty;
}
