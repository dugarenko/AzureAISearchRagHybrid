using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class CreateRagSettingsCommandValidatorTests
{
	private readonly CreateRagSettingsCommandValidator _validator;

	public CreateRagSettingsCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new CreateRagSettingsCommandValidator(localizerMock.Object);
	}

	private static CreateRagSettingsCommand ValidCommand()
	{
		return new CreateRagSettingsCommand
		{
			Name = "Default",
			ChunkSize = 512,
			ChunkOverlap = 64,
			TopK = 5,
			Temperature = 0.7m,
			MaxTokens = 2000,
			EmbeddingModelId = 1,
			ChatModelId = 1,
			SearchIndexId = 1,
			IsDefault = false
		};
	}
}
