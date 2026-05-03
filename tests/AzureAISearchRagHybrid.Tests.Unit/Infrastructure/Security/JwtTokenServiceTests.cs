using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Configuration;
using AzureAISearchRagHybrid.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class JwtTokenServiceTests
{
	private const string Secret = "super-secret-test-key-that-is-long-enough-for-hmac-sha256";
	private const string Issuer = "test-issuer";
	private const string Audience = "test-audience";
	private const int ExpiryMinutes = 60;

	private readonly JwtTokenService _service;

	public JwtTokenServiceTests()
	{
		var options = Options.Create(new JwtOptions
		{
			Secret = Secret,
			Issuer = Issuer,
			Audience = Audience,
			AccessTokenExpiryMinutes = ExpiryMinutes
		});
		_service = new JwtTokenService(options);
	}

	private static User BuildUser(int id = 1, string email = "user@example.com")
	{
		return new User
		{
			Id = id,
			Email = email,
			FirstName = "Jan",
			LastName = "Kowalski",
			PasswordHash = "hash",
			IsActive = true
		};
	}
}
