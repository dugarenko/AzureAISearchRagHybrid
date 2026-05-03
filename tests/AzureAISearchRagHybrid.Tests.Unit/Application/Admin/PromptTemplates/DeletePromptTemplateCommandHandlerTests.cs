using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class DeletePromptTemplateCommandHandlerTests
{
	private readonly Mock<IPromptTemplateRepository> _templatesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly DeletePromptTemplateCommandHandler _handler;

	public DeletePromptTemplateCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_handler = new DeletePromptTemplateCommandHandler(
			_templatesMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static PromptTemplate BuildTemplate(int id = 1, bool isDefault = false) => new()
	{
		Id = id,
		Name = "Template",
		SystemPrompt = "System",
		ContextTemplate = "Ctx",
		IsDefault = isDefault,
		IsActive = true,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system"
	};
}
