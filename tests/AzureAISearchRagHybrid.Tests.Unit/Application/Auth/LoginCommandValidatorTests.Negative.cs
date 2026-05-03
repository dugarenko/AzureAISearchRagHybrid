using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class LoginCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyEmail_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("", "password123");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Email");
	}

	[Fact]
	public void Validate_InvalidEmailFormat_MissingAt_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("notanemail", "password123");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Email");
	}

	[Fact]
	public void Validate_InvalidEmailFormat_MissingDomain_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("user@", "password123");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Email");
	}

	[Fact]
	public void Validate_WhitespaceEmail_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("   ", "password123");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Email");
	}

	[Fact]
	public void Validate_EmptyPassword_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("user@example.com", "");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Password");
	}

	[Fact]
	public void Validate_PasswordTooShort_FiveChars_ShouldFail()
	{
		// Arrange - 5 znaków, minimum to 6
		var command = new LoginCommand("user@example.com", "12345");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Password");
	}

	[Fact]
	public void Validate_WhitespacePassword_ShouldFail()
	{
		// Arrange
		var command = new LoginCommand("user@example.com", "     ");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Password");
	}

	[Fact]
	public void Validate_BothFieldsInvalid_ShouldReturnMultipleErrors()
	{
		// Arrange
		var command = new LoginCommand("", "12");

		// Act
		var result = _validator.Validate(command);

		// Assert
		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}

	[Fact]
	public void Validate_PasswordFiveChars_ShouldFail()
	{
		var command = new LoginCommand("user@example.com", "12345");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Password");
	}

	[Fact]
	public void Validate_PasswordOneChar_ShouldFail()
	{
		var command = new LoginCommand("user@example.com", "a");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Password");
	}
}
