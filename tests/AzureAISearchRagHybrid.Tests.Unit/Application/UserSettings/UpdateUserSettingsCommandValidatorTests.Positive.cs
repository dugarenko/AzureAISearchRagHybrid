using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class UpdateUserSettingsCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand());

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TitleNull_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { DefaultConversationTitle = null });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TitleAtMaxLength_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { DefaultConversationTitle = new string('x', 200) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_MaxMessagesInViewAtMinimum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { MaxMessagesInView = 10 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_MaxMessagesInViewAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { MaxMessagesInView = 200 });

		result.IsValid.Should().BeTrue();
	}
}
