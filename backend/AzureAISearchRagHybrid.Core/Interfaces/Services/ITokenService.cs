using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Wynik zwrócony przez serwis tokenów.
/// </summary>
public sealed class TokenResult
{
	/// <summary>Wygenerowany token JWT.</summary>
	public string Token { get; set; } = string.Empty;
	/// <summary>Czas ważności tokenu w sekundach.</summary>
	public int ExpiresIn { get; set; }
	/// <summary>Data i czas wygaśnięcia tokenu (UTC).</summary>
	public DateTime ExpiresAt { get; set; }
}

/// <summary>
/// Generuje i weryfikuje tokeny JWT dostępu oraz refresh tokeny.
/// </summary>
public interface ITokenService
{
	/// <summary>Generuje token JWT dla podanego użytkownika i jego ról.</summary>
	Task<Result<TokenResult>> GenerateTokenAsync(
		User user,
		IReadOnlyList<string> roles,
		CancellationToken cancellationToken = default);

	/// <summary>Weryfikuje token JWT i zwraca identyfikator użytkownika.</summary>
	bool ValidateToken(string token, out int userId);

	/// <summary>
	/// Generuje kryptograficznie bezpieczny refresh token (64 bajty Base64 URL-safe).
	/// </summary>
	string GenerateRefreshToken();
}
