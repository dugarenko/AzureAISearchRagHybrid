using AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class GetAllAiModelsQueryHandlerTests
{
	private readonly Mock<IAiModelsRepository> _aiModelsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetAllAiModelsQueryHandler _handler;

	public GetAllAiModelsQueryHandlerTests()
	{
		_handler = new GetAllAiModelsQueryHandler(
			_aiModelsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static AiModel BuildModel(int id, string name, bool isActive = true) => new()
	{
		Id = id,
		Name = name,
		TypeId = 1,
		IsActive = isActive,
		SortOrder = 0,
		CreatedAt = DateTime.UtcNow,
		Type = new AiModelType { Id = 1, Name = "Chat" }
	};
}