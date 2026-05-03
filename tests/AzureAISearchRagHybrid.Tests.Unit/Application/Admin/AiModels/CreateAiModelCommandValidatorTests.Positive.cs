using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class CreateAiModelCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand());

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameAtMaxLength_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 100) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_SortOrderZero_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = 0 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameAtMaxLength_100Chars_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 100) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameOneChar_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = "x" });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TypeIdOne_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { TypeId = 1 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_SortOrderMaxInt_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = int.MaxValue });

		result.IsValid.Should().BeTrue();
	}
}
