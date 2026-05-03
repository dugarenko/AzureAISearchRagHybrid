using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyCurrentPassword_ShouldFail()
	{
		var result = _validator.Validate(Build(current: ""));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "CurrentPassword");
	}

	[Fact]
	public void Validate_WhitespaceCurrentPassword_ShouldFail()
	{
		var result = _validator.Validate(Build(current: "   "));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "CurrentPassword");
	}

	[Fact]
	public void Validate_EmptyNewPassword_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: ""));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}

	[Fact]
	public void Validate_NewPasswordSevenChars_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: "Abcdef1"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}

	[Fact]
	public void Validate_NewPasswordNoUppercase_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: "abcdef1g"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}

	[Fact]
	public void Validate_NewPasswordNoLowercase_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: "ABCDEF1G"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}

	[Fact]
	public void Validate_NewPasswordNoDigit_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: "Abcdefgh"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}

	[Fact]
	public void Validate_BothFieldsEmpty_ShouldReturnMultipleErrors()
	{
		var result = _validator.Validate(Build(current: "", newPass: ""));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}

	[Fact]
	public void Validate_NewPasswordWhitespaceOnly_ShouldFail()
	{
		var result = _validator.Validate(Build(newPass: "        "));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
	}
}
