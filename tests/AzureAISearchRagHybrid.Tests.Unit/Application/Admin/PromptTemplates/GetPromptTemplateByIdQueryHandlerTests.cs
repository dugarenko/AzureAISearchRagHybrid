using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class GetPromptTemplateByIdQueryHandlerTests
{
	private readonly Mock<IPromptTemplateRepository> _templatesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetPromptTemplateByIdQueryHandler _handler;

	public GetPromptTemplateByIdQueryHandlerTests()
	{
		_handler = new GetPromptTemplateByIdQueryHandler(_templatesMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static PromptTemplate BuildTemplate(int id, string name = "Template") => new()
	{
		Id = id,
		Name = name,
		SystemPrompt = "sys",
		ContextTemplate = "ctx",
		IsActive = true,
		IsDefault = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
