using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyName_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Name = "" });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_NameTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 101) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_TypeIdZero_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { TypeId = 0 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "TypeId");
	}

	[Fact]
	public void Validate_SortOrderNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = -1 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SortOrder");
	}
}
