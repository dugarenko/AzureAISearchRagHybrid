namespace AzureAISearchRagHybrid.Infrastructure.Security;

using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Implementacja serwisu tokenów JWT, generująca i weryfikująca tokeny dostępu
/// podpisane kluczem symetrycznym HMAC-SHA256.
/// </summary>
public class JwtTokenService : ITokenService
{
	private readonly JwtOptions _options;

	/// <summary>
	/// Inicjalizuje serwis tokenów JWT.
	/// </summary>
	/// <param name="options">Opcje konfiguracyjne JWT (klucz, issuer, audience, czas ważności).</param>
	public JwtTokenService(IOptions<JwtOptions> options)
	{
		_options = options.Value;
	}

	/// <summary>
	/// Generuje token dostępu JWT dla podanego użytkownika z jego rolami.
	/// Token zawiera claims: sub, email, jti, givenName, familyName, nameidentifier, name i role.
	/// </summary>
	/// <param name="user">Użytkownik, dla którego generowany jest token.</param>
	/// <param name="roles">Lista nazw ról użytkownika dołączana jako claims.</param>
	/// <param name="cancellationToken">Token anulowania (nieobsługiwany — operacja synchroniczna).</param>
	/// <returns><see cref="Result{T}"/> z <see cref="TokenResult"/> zawierającym token i czas ważności.</returns>
	public Task<Result<TokenResult>> GenerateTokenAsync(
		User user,
		IReadOnlyList<string> roles,
		CancellationToken cancellationToken = default)
	{
		var claims = new List<Claim>
		{
			new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new(JwtRegisteredClaimNames.Email, user.Email),
			new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
			new(JwtRegisteredClaimNames.GivenName, user.FirstName),
			new(JwtRegisteredClaimNames.FamilyName, user.LastName),
			new(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new(ClaimTypes.Name, user.FullName),
		};

		foreach (var role in roles)
			claims.Add(new Claim(ClaimTypes.Role, role));

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
		var expiresAt = DateTime.UtcNow.AddMinutes(_options.AccessTokenExpiryMinutes);

		var token = new JwtSecurityToken(
			issuer: _options.Issuer,
			audience: _options.Audience,
			claims: claims,
			expires: expiresAt,
			signingCredentials: creds);

		var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

		var result = new TokenResult
		{
			Token = tokenString,
			ExpiresIn = _options.AccessTokenExpiryMinutes * 60,
			ExpiresAt = expiresAt,
		};

		return Task.FromResult(Result.Success(result));
	}

	/// <summary>
	/// Generuje kryptograficznie bezpieczny refresh token jako Base64 URL-safe string (64 bajty).
	/// </summary>
	public string GenerateRefreshToken()
	{
		var bytes = RandomNumberGenerator.GetBytes(64);
		return Convert.ToBase64String(bytes)
			.Replace('+', '-')
			.Replace('/', '_')
			.TrimEnd('=');
	}

	/// <summary>
	/// Weryfikuje podany token JWT i wyciąga identyfikator użytkownika z claim <c>NameIdentifier</c>.
	/// </summary>
	/// <param name="token">Token JWT do weryfikacji.</param>
	/// <param name="userId">Identyfikator użytkownika wyciągnięty z tokenu lub 0 w przypadku błędu.</param>
	/// <returns><c>true</c> jeśli token jest ważny i zawiera poprawny identyfikator; w przeciwnym razie <c>false</c>.</returns>
	public bool ValidateToken(string token, out int userId)
	{
		userId = 0;

		try
		{
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
			var handler = new JwtSecurityTokenHandler();

			var validationParameters = new TokenValidationParameters
			{
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = key,
				ValidateIssuer = true,
				ValidIssuer = _options.Issuer,
				ValidateAudience = true,
				ValidAudience = _options.Audience,
				ValidateLifetime = true,
				ClockSkew = TimeSpan.Zero,
			};

			var principal = handler.ValidateToken(token, validationParameters, out _);

			var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
			if (int.TryParse(value, out var id))
			{
				userId = id;
				return true;
			}

			return false;
		}
		catch
		{
			return false;
		}
	}
}
