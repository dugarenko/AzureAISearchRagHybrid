using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class UpdatePromptTemplateCommandValidatorTests
{
	private readonly UpdatePromptTemplateCommandValidator _validator;

	public UpdatePromptTemplateCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new UpdatePromptTemplateCommandValidator(localizerMock.Object);
	}

	private static UpdatePromptTemplateCommand ValidCommand()
	{
		return new UpdatePromptTemplateCommand
		{
			Id = 1,
			Name = "Updated Template",
			Description = null,
			SystemPrompt = "You are a helpful assistant.",
			ContextTemplate = "Context: {context}",
			IsDefault = false
		};
	}
}
