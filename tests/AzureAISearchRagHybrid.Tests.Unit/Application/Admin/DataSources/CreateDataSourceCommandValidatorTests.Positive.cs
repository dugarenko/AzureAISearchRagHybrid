using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.TestValidate(Valid());
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_ValidCommandWithOptionalFields_ShouldPass()
	{
		var cmd = new CreateDataSourceCommand("Source", 2, "Description", "connstr", "{}");
		var result = _validator.TestValidate(cmd);
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_NameAtMaxLength_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Name = new string('A', 200) });
		result.ShouldNotHaveValidationErrorFor(x => x.Name);
	}

	[Fact]
	public void Validate_DataSourceTypeIdOne_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { DataSourceTypeId = 1 });
		result.ShouldNotHaveValidationErrorFor(x => x.DataSourceTypeId);
	}

	[Fact]
	public void Validate_NullDescription_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Description = null });
		result.ShouldNotHaveValidationErrorFor(x => x.Description);
	}

	[Fact]
	public void Validate_NullConnectionString_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { ConnectionString = null });
		result.ShouldNotHaveValidationErrorFor(x => x.ConnectionString);
	}

	[Fact]
	public void Validate_NameOneChar_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Name = "X" });
		result.ShouldNotHaveValidationErrorFor(x => x.Name);
	}

	[Fact]
	public void Validate_DescriptionAtMaxLength_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { Description = new string('x', 1000) });
		result.ShouldNotHaveValidationErrorFor(x => x.Description);
	}

	[Fact]
	public void Validate_ConnectionStringAtMaxLength_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { ConnectionString = new string('x', 2000) });
		result.ShouldNotHaveValidationErrorFor(x => x.ConnectionString);
	}
}
