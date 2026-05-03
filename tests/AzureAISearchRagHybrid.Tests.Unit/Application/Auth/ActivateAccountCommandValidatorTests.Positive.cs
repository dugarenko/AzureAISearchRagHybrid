using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandValidatorTests
{
	[Fact]
	public void Validate_ValidToken_ShouldPass()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand("abc123token"));
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_TokenOneChar_ShouldPass()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand("x"));
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_TokenWithSpecialChars_ShouldPass()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand("abc!@#$%^&*()-_=+[]{}|;:',.<>?/`~"));
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_TokenGuid_ShouldPass()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand(Guid.NewGuid().ToString()));
		result.ShouldNotHaveAnyValidationErrors();
	}
}
