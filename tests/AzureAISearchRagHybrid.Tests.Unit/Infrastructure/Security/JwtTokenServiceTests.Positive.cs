using FluentAssertions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class JwtTokenServiceTests
{
	[Fact]
	public async Task GenerateTokenAsync_ValidUser_ShouldReturnSuccess()
	{
		var result = await _service.GenerateTokenAsync(BuildUser(), ["Admin"], default);

		result.IsSuccess.Should().BeTrue();
		result.Value.Token.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public async Task GenerateTokenAsync_ShouldReturnBearerToken()
	{
		var result = await _service.GenerateTokenAsync(BuildUser(), ["User"], default);

		var handler = new JwtSecurityTokenHandler();
		handler.CanReadToken(result.Value.Token).Should().BeTrue();
	}

	[Fact]
	public async Task GenerateTokenAsync_ShouldContainEmailClaim()
	{
		var user = BuildUser(email: "jan@example.com");

		var result = await _service.GenerateTokenAsync(user, [], default);

		var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.Token);
		token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "jan@example.com");
	}

	[Fact]
	public async Task GenerateTokenAsync_ShouldContainSubClaim()
	{
		var user = BuildUser(id: 42);

		var result = await _service.GenerateTokenAsync(user, [], default);

		var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.Token);
		token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "42");
	}

	[Fact]
	public async Task GenerateTokenAsync_WithRoles_ShouldContainRoleClaims()
	{
		var result = await _service.GenerateTokenAsync(BuildUser(), ["Admin", "User"], default);

		var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.Token);
		var roles = token.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
		roles.Should().Contain("Admin");
		roles.Should().Contain("User");
	}

	[Fact]
	public async Task GenerateTokenAsync_ShouldReturnCorrectExpiresIn()
	{
		var result = await _service.GenerateTokenAsync(BuildUser(), [], default);

		result.Value.ExpiresIn.Should().Be(ExpiryMinutes * 60);
	}

	[Fact]
	public async Task GenerateTokenAsync_ShouldSetExpiryInFuture()
	{
		var before = DateTime.UtcNow;

		var result = await _service.GenerateTokenAsync(BuildUser(), [], default);

		result.Value.ExpiresAt.Should().BeAfter(before);
	}

	[Fact]
	public async Task ValidateToken_ValidToken_ShouldReturnTrueAndUserId()
	{
		var user = BuildUser(id: 7);
		var tokenResult = await _service.GenerateTokenAsync(user, [], default);

		var valid = _service.ValidateToken(tokenResult.Value.Token, out var userId);

		valid.Should().BeTrue();
		userId.Should().Be(7);
	}

	[Fact]
	public void GenerateRefreshToken_ShouldReturnNonEmptyString()
	{
		var token = _service.GenerateRefreshToken();

		token.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public void GenerateRefreshToken_ShouldReturnUrlSafeBase64()
	{
		var token = _service.GenerateRefreshToken();

		// URL-safe Base64 używa '-' i '_' zamiast '+' i '/', bez paddingu '='
		token.Should().MatchRegex(@"^[A-Za-z0-9\-_]+$");
	}

	[Fact]
	public void GenerateRefreshToken_ShouldHaveExpectedLength()
	{
		var token = _service.GenerateRefreshToken();

		// 64 bajty → 86 znaków w Base64 URL-safe bez paddingu
		token.Length.Should().Be(86);
	}

	[Fact]
	public void GenerateRefreshToken_TwoCallsShouldReturnDifferentValues()
	{
		var first = _service.GenerateRefreshToken();
		var second = _service.GenerateRefreshToken();

		first.Should().NotBe(second);
	}
}
