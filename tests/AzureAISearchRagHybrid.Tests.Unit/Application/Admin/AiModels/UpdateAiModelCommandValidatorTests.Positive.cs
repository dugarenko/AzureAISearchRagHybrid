using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand());

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_SortOrderZero_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = 0 });

		result.IsValid.Should().BeTrue();
	}
}
