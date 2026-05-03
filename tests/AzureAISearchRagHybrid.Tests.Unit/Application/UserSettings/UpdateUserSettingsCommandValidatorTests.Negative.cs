using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class UpdateUserSettingsCommandValidatorTests
{
	[Fact]
	public void Validate_TitleTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { DefaultConversationTitle = new string('x', 201) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "DefaultConversationTitle");
	}

	[Fact]
	public void Validate_MaxMessagesInViewBelowMinimum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { MaxMessagesInView = 9 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "MaxMessagesInView");
	}

	[Fact]
	public void Validate_MaxMessagesInViewAboveMaximum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { MaxMessagesInView = 201 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "MaxMessagesInView");
	}
}
