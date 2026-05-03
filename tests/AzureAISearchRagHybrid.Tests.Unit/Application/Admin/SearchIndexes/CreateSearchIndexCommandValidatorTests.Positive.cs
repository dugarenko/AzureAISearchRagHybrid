using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class CreateSearchIndexCommandValidatorTests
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
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 200) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameOneChar_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = "x" });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameExactly200Chars_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 200) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_SortOrderZero_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = 0 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_SortOrderPositive_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = 10 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_EmptyIndexSchema_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { IndexSchema = "" });

		result.IsValid.Should().BeTrue();
	}
}
