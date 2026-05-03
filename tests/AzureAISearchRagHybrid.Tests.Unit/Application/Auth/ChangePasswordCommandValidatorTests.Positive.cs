using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandValidatorTests
{
	[Fact]
	public void Validate_ValidPasswords_ShouldPass()
	{
		var result = _validator.Validate(Build());
		result.IsValid.Should().BeTrue();
	}

	[Theory]
	[InlineData("Abcdefg1")]
	[InlineData("Password1")]
	[InlineData("Aa1bbbbb")]
	[InlineData("AAAAAAA1a")]
	public void Validate_NewPasswordMeetsComplexity_ShouldPass(string newPassword)
	{
		var result = _validator.Validate(Build(newPass: newPassword));
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NewPasswordExactlyEightChars_ShouldPassLengthRule()
	{
		var result = _validator.Validate(Build(newPass: "Abcdef1g"));
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NewPasswordVeryLong_ShouldPass()
	{
		var longPass = "Aa1" + new string('b', 97);
		var result = _validator.Validate(Build(newPass: longPass));
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NewPasswordAllConditionsMet_ShouldPass()
	{
		var result = _validator.Validate(Build(newPass: "Abcdefg1"));
		result.IsValid.Should().BeTrue();
	}
}
