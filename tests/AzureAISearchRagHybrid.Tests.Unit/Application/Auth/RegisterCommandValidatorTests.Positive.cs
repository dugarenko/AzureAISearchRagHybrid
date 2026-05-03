using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.TestValidate(Valid());
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_ValidEmail_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Email = "valid@domain.com" });
		result.ShouldNotHaveValidationErrorFor(x => x.Email);
	}

	[Fact]
	public void Validate_PasswordAtMinLength_SixChars_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Password = "Abcde1" });
		result.ShouldNotHaveValidationErrorFor(x => x.Password);
	}
}
