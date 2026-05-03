namespace AzureAISearchRagHybrid.Infrastructure.Configuration;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Opcje konfiguracyjne dla tokenów JWT (JSON Web Token).
/// Sekcja konfiguracyjna: <c>Authentication:Jwt</c>.
/// </summary>
public class JwtOptions
{
	/// <summary>Nazwa sekcji konfiguracyjnej w pliku appsettings.json.</summary>
	public const string SectionName = "Authentication:Jwt";

	/// <summary>Tajny klucz symetryczny używany do podpisywania i weryfikacji tokenów (HMAC-SHA256).</summary>
	[Required]
	public string Secret { get; set; } = string.Empty;

	/// <summary>Wydawca tokenu JWT (pole <c>iss</c>). Musi być zgodny z wartością weryfikowaną po stronie odbiorcy.</summary>
	[Required]
	public string Issuer { get; set; } = string.Empty;

	/// <summary>Odbiorca tokenu JWT (pole <c>aud</c>). Musi być zgodny z wartością weryfikowaną po stronie odbiorcy.</summary>
	[Required]
	public string Audience { get; set; } = string.Empty;

	/// <summary>Czas ważności tokenu dostępu wyrażony w minutach.</summary>
	public int AccessTokenExpiryMinutes { get; set; }

	/// <summary>Czas ważności tokenu odświeżającego wyrażony w dniach.</summary>
	public int RefreshTokenExpiryDays { get; set; }
}
