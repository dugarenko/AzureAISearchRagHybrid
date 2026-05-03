using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandValidatorTests
{
	private readonly UpdateAiModelCommandValidator _validator;

	public UpdateAiModelCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new UpdateAiModelCommandValidator(localizerMock.Object);
	}

	private static UpdateAiModelCommand ValidCommand() => new()
	{
		Id = 1,
		Name = "gpt-4o",
		TypeId = 1,
		SortOrder = 0,
		IsActive = true
	};
}