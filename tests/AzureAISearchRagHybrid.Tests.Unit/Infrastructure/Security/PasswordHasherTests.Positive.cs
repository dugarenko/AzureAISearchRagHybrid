using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class PasswordHasherTests
{
	[Fact]
	public void Hash_ValidPassword_ShouldReturnNonEmptyString()
	{
		var hash = _hasher.Hash("SecretP@ss1");

		hash.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public void Hash_ValidPassword_ShouldReturnBCryptFormat()
	{
		var hash = _hasher.Hash("SecretP@ss1");

		hash.Should().StartWith("$2");
	}

	[Fact]
	public void Hash_SamePasswordTwice_ShouldReturnDifferentHashes()
	{
		var hash1 = _hasher.Hash("SamePassword1");
		var hash2 = _hasher.Hash("SamePassword1");

		hash1.Should().NotBe(hash2);
	}

	[Fact]
	public void Hash_DifferentPasswords_ShouldReturnDifferentHashes()
	{
		var hash1 = _hasher.Hash("Password1");
		var hash2 = _hasher.Hash("Password2");

		hash1.Should().NotBe(hash2);
	}

	[Fact]
	public void Verify_CorrectPassword_ShouldReturnTrue()
	{
		const string password = "MySecurePass!";
		var hash = _hasher.Hash(password);

		var result = _hasher.Verify(password, hash);

		result.Should().BeTrue();
	}

	[Fact]
	public void Verify_CorrectPasswordAgainstPrecomputedHash_ShouldReturnTrue()
	{
		const string password = "TestPassword123";
		var hash = _hasher.Hash(password);

		_hasher.Verify(password, hash).Should().BeTrue();
	}
}
