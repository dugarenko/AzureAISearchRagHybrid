using AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class GetAiModelsQueryHandlerTests
{
	private readonly Mock<IAiModelsRepository> _aiModelsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetAiModelsQueryHandler _handler;

	public GetAiModelsQueryHandlerTests()
	{
		_handler = new GetAiModelsQueryHandler(
			_aiModelsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static AiModelType BuildType(int id, string name) => new() { Id = id, Name = name };

	private static AiModel BuildModel(int id, string name, AiModelType type) => new()
	{
		Id = id,
		Name = name,
		TypeId = type.Id,
		IsActive = true,
		SortOrder = 0,
		CreatedAt = DateTime.UtcNow,
		Type = type
	};
}
