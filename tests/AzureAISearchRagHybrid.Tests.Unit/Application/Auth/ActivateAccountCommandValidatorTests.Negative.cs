using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyToken_ShouldFail()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand(""));
		result.ShouldHaveValidationErrorFor(x => x.Token);
	}

	[Fact]
	public void Validate_WhitespaceToken_ShouldFail()
	{
		var result = _validator.TestValidate(new ActivateAccountCommand("   "));
		result.ShouldHaveValidationErrorFor(x => x.Token);
	}
}
