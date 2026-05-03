using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandValidatorTests
{
	private readonly UpdateApplicationSettingCommandValidator _validator;

	public UpdateApplicationSettingCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new UpdateApplicationSettingCommandValidator(localizerMock.Object);
	}
}
