using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandValidatorTests
{
	[Fact]
	public void Validate_ValidValue_ShouldPass()
	{
		var command = new UpdateApplicationSettingCommand { Id = 1, Value = "Some value" };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_EmptyValue_ShouldPass()
	{
		var command = new UpdateApplicationSettingCommand { Id = 1, Value = "" };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ValueAtMaxLength_ShouldPass()
	{
		var command = new UpdateApplicationSettingCommand { Id = 1, Value = new string('x', 500) };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}
}
