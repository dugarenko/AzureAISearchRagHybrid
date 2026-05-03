using AzureAISearchRagHybrid.Infrastructure.Configuration;
using AzureAISearchRagHybrid.Infrastructure.Security;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class JwtTokenServiceTests
{
	[Fact]
	public void ValidateToken_InvalidToken_ShouldReturnFalse()
	{
		var valid = _service.ValidateToken("not.a.jwt.token", out var userId);

		valid.Should().BeFalse();
		userId.Should().Be(0);
	}

	[Fact]
	public void ValidateToken_EmptyToken_ShouldReturnFalse()
	{
		var valid = _service.ValidateToken("", out _);

		valid.Should().BeFalse();
	}

	[Fact]
	public async Task ValidateToken_TokenSignedWithDifferentSecret_ShouldReturnFalse()
	{
		var otherOptions = Options.Create(new JwtOptions
		{
			Secret = "completely-different-secret-key-that-is-also-long-enough",
			Issuer = Issuer,
			Audience = Audience,
			AccessTokenExpiryMinutes = ExpiryMinutes
		});
		var otherService = new JwtTokenService(otherOptions);

		var tokenResult = await otherService.GenerateTokenAsync(BuildUser(id: 1), [], default);

		var valid = _service.ValidateToken(tokenResult.Value.Token, out _);

		valid.Should().BeFalse();
	}
}
