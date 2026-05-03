using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyName_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Name = "" });
		result.ShouldHaveValidationErrorFor(x => x.Name);
	}

	[Fact]
	public void Validate_NameTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Name = new string('A', 201) });
		result.ShouldHaveValidationErrorFor(x => x.Name);
	}

	[Fact]
	public void Validate_DataSourceTypeIdZero_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { DataSourceTypeId = 0 });
		result.ShouldHaveValidationErrorFor(x => x.DataSourceTypeId);
	}

	[Fact]
	public void Validate_DataSourceTypeIdNegative_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { DataSourceTypeId = -1 });
		result.ShouldHaveValidationErrorFor(x => x.DataSourceTypeId);
	}

	[Fact]
	public void Validate_DescriptionTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Description = new string('x', 1001) });
		result.ShouldHaveValidationErrorFor(x => x.Description);
	}

	[Fact]
	public void Validate_ConnectionStringTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { ConnectionString = new string('x', 2001) });
		result.ShouldHaveValidationErrorFor(x => x.ConnectionString);
	}

	[Fact]
	public void Validate_DescriptionAtMaxPlusOne_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Description = new string('x', 1001) });
		result.ShouldHaveValidationErrorFor(x => x.Description);
	}

	[Fact]
	public void Validate_AllInvalidFields_ShouldReturnMultipleErrors()
	{
		var cmd = new CreateDataSourceCommand("", 0, null, null, null);

		var result = _validator.TestValidate(cmd);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
