using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandValidatorTests
{
	[Fact]
	public void Validate_ValueTooLong_ShouldFail()
	{
		var command = new UpdateApplicationSettingCommand { Id = 1, Value = new string('x', 501) };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Value");
	}
}
