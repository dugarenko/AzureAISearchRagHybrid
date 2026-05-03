using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyEmail_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Email = "" });
		result.ShouldHaveValidationErrorFor(x => x.Email);
	}

	[Fact]
	public void Validate_InvalidEmailFormat_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Email = "not-an-email" });
		result.ShouldHaveValidationErrorFor(x => x.Email);
	}

	[Fact]
	public void Validate_EmailTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Email = new string('a', 251) + "@x.com" });
		result.ShouldHaveValidationErrorFor(x => x.Email);
	}

	[Fact]
	public void Validate_EmptyPassword_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Password = "" });
		result.ShouldHaveValidationErrorFor(x => x.Password);
	}

	[Fact]
	public void Validate_PasswordTooShort_FiveChars_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Password = "Ab1!x" });
		result.ShouldHaveValidationErrorFor(x => x.Password);
	}

	[Fact]
	public void Validate_PasswordTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Password = new string('a', 101) });
		result.ShouldHaveValidationErrorFor(x => x.Password);
	}

	[Fact]
	public void Validate_EmptyFirstName_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FirstName = "" });
		result.ShouldHaveValidationErrorFor(x => x.FirstName);
	}

	[Fact]
	public void Validate_FirstNameTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FirstName = new string('A', 101) });
		result.ShouldHaveValidationErrorFor(x => x.FirstName);
	}

	[Fact]
	public void Validate_EmptyLastName_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { LastName = "" });
		result.ShouldHaveValidationErrorFor(x => x.LastName);
	}

	[Fact]
	public void Validate_AllFieldsInvalid_ShouldReturnMultipleErrors()
	{
		var cmd = new RegisterCommand("", "", "", "");
		var result = _validator.TestValidate(cmd);
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
