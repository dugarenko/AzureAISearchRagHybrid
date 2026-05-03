using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class PasswordHasherTests
{
	[Fact]
	public void Verify_WrongPassword_ShouldReturnFalse()
	{
		var hash = _hasher.Hash("CorrectPassword");

		var result = _hasher.Verify("WrongPassword", hash);

		result.Should().BeFalse();
	}

	[Fact]
	public void Verify_EmptyPassword_AgainstValidHash_ShouldReturnFalse()
	{
		var hash = _hasher.Hash("RealPassword");

		var result = _hasher.Verify("", hash);

		result.Should().BeFalse();
	}

	[Fact]
	public void Verify_PasswordWithDifferentCase_ShouldReturnFalse()
	{
		var hash = _hasher.Hash("password");

		var result = _hasher.Verify("PASSWORD", hash);

		result.Should().BeFalse();
	}
}
