using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class UpdatePromptTemplateCommandHandlerTests
{
	private readonly Mock<IPromptTemplateRepository> _templatesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdatePromptTemplateCommandHandler _handler;

	public UpdatePromptTemplateCommandHandlerTests()
	{
		_handler = new UpdatePromptTemplateCommandHandler(
			_templatesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static PromptTemplate BuildTemplate(int id = 1, string name = "Old Name") => new()
	{
		Id = id,
		Name = name,
		SystemPrompt = "Old prompt",
		ContextTemplate = "Old ctx",
		IsDefault = false,
		IsActive = true,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system"
	};

	private static UpdatePromptTemplateCommand BuildCommand(
		int id = 1,
		string name = "New Name",
		bool isDefault = false,
		bool isActive = true) =>
		new() { Id = id, Name = name, SystemPrompt = "New prompt", ContextTemplate = "New ctx", IsDefault = isDefault, IsActive = isActive };
}
