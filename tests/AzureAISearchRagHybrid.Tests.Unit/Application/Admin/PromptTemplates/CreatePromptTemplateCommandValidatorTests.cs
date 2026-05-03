using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class CreatePromptTemplateCommandValidatorTests
{
	private readonly CreatePromptTemplateCommandValidator _validator;

	public CreatePromptTemplateCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new CreatePromptTemplateCommandValidator(localizerMock.Object);
	}

	private static CreatePromptTemplateCommand ValidCommand() => new()
	{
		Name = "My Template",
		Description = null,
		SystemPrompt = "You are a helpful assistant.",
		ContextTemplate = "Context: {context}",
		IsDefault = false
	};
}
