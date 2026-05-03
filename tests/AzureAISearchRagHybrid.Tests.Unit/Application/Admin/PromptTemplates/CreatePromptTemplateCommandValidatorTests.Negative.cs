using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class CreatePromptTemplateCommandValidatorTests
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
	public void Validate_DescriptionTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Description = new string('x', 1001) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Description");
	}

	[Fact]
	public void Validate_EmptySystemPrompt_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { SystemPrompt = "" });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SystemPrompt");
	}

	[Fact]
	public void Validate_SystemPromptTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { SystemPrompt = new string('x', 10001) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SystemPrompt");
	}

	[Fact]
	public void Validate_EmptyContextTemplate_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ContextTemplate = "" });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ContextTemplate");
	}

	[Fact]
	public void Validate_ContextTemplateTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ContextTemplate = new string('x', 10001) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ContextTemplate");
	}

	[Fact]
	public void Validate_AllRequiredFieldsEmpty_ShouldReturnMultipleErrors()
	{
		var cmd = ValidCommand() with { Name = "", SystemPrompt = "", ContextTemplate = "" };

		var result = _validator.Validate(cmd);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
