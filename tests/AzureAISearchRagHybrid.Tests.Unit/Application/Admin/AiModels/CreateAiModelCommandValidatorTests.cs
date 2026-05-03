using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class CreateAiModelCommandValidatorTests
{
	private readonly CreateAiModelCommandValidator _validator;

	public CreateAiModelCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new CreateAiModelCommandValidator(localizerMock.Object);
	}

	private static CreateAiModelCommand ValidCommand() => new()
	{
		Name = "gpt-4o",
		TypeId = 1,
		SortOrder = 0,
		IsActive = true
	};
}