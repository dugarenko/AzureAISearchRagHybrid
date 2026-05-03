using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class LoginCommandValidatorTests
{
	[Fact]
	public void Validate_ValidEmailAndPassword_ShouldPass()
	{
		// Arrange
		var command = new LoginCommand("user@example.com", "SecureP@ss1");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ValidEmailWithSubdomain_ShouldPass()
	{
		// Arrange
		var command = new LoginCommand("admin@mail.contoso.com", "password123");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_PasswordAtMinLength_SixChars_ShouldPass()
	{
		// Arrange - dokładnie 6 znaków
		var command = new LoginCommand("user@example.com", "123456");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_EmailAtMaxLength_ShouldPass()
	{
		// 254 znaki to RFC 5321 maksimum dla adresu email
		var local = new string('a', 243);
		var command = new LoginCommand($"{local}@x.com", "password123");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_EmailWithPlusSign_ShouldPass()
	{
		var command = new LoginCommand("user+alias@example.com", "password123");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_PasswordExactlySixChars_ShouldPass()
	{
		var command = new LoginCommand("user@example.com", "123456");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}
}
