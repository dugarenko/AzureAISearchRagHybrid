using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class CreateSearchIndexCommandValidatorTests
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
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 201) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_NameExactly201Chars_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 201) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_SortOrderNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { SortOrder = -1 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SortOrder");
	}

	[Fact]
	public void Validate_AllFieldsInvalid_ShouldReturnMultipleErrors()
	{
		var cmd = ValidCommand() with { Name = "", SortOrder = -1, IndexSchema = "" };
		var result = _validator.Validate(cmd);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
