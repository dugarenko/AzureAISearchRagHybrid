using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class UpdatePromptTemplateCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand());

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_DescriptionNull_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Description = null });

		result.IsValid.Should().BeTrue();
	}
}
