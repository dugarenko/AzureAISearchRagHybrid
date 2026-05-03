using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin;

public partial class UpdateRagSettingsValidatorTests
{
	private readonly UpdateRagSettingsCommandValidator _validator;

	public UpdateRagSettingsValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new UpdateRagSettingsCommandValidator(localizerMock.Object);
	}

	private static UpdateRagSettingsCommand ValidCommand() => new()
	{
		Id = 1,
		Name = "Default Settings",
		ChunkSize = 512,
		ChunkOverlap = 64,
		TopK = 5,
		Temperature = 0.7m,
		MaxTokens = 1000,
		EmbeddingModelId = 1,
		ChatModelId = 1,
		SearchIndexId = 1,
		IsDefault = false
	};
}
