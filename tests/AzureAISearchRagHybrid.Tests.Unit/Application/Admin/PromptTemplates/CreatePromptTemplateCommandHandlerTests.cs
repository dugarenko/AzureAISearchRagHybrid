using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class CreatePromptTemplateCommandHandlerTests
{
	private readonly Mock<IPromptTemplateRepository> _templatesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly CreatePromptTemplateCommandHandler _handler;

	public CreatePromptTemplateCommandHandlerTests()
	{
		_handler = new CreatePromptTemplateCommandHandler(
			_templatesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static CreatePromptTemplateCommand BuildCommand(
		string name = "  Template A  ",
		bool isDefault = false) =>
		new() { Name = name, SystemPrompt = "System prompt", ContextTemplate = "Context {context}", IsDefault = isDefault };

	private static PromptTemplate BuildTemplate(int id = 1, string name = "Template A") => new()
	{
		Id = id,
		Name = name,
		SystemPrompt = "System prompt",
		ContextTemplate = "Context {context}",
		IsDefault = false,
		IsActive = true,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin@test.com"
	};
}
