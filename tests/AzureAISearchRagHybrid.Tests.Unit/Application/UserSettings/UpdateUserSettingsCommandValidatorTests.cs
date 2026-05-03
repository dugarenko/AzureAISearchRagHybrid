using AzureAISearchRagHybrid.Application.UserSettings.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class UpdateUserSettingsCommandValidatorTests
{
	private readonly UpdateUserSettingsCommandValidator _validator;

	public UpdateUserSettingsCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new UpdateUserSettingsCommandValidator(localizerMock.Object);
	}

	private static UpdateUserSettingsCommand ValidCommand()
	{
		return new UpdateUserSettingsCommand
		{
			DefaultConversationTitle = null,
			MaxMessagesInView = 50
		};
	}
}
