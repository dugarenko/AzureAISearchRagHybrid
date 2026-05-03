using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class GetPromptTemplatesQueryHandlerTests
{
	private readonly Mock<IPromptTemplateRepository> _templatesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetPromptTemplatesQueryHandler _handler;

	public GetPromptTemplatesQueryHandlerTests()
	{
		_handler = new GetPromptTemplatesQueryHandler(_templatesMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static PromptTemplate BuildTemplate(int id, string name = "Tmpl", bool isActive = true) => new()
	{
		Id = id,
		Name = name,
		SystemPrompt = "sys",
		ContextTemplate = "ctx",
		IsActive = isActive,
		IsDefault = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
