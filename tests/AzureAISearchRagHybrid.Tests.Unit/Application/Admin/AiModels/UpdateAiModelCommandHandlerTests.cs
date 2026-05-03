using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandHandlerTests
{
	private readonly Mock<IAiModelsRepository> _aiModelsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdateAiModelCommandHandler _handler;

	public UpdateAiModelCommandHandlerTests()
	{
		_handler = new UpdateAiModelCommandHandler(
			_aiModelsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns("admin@test.com");
	}

	private static AiModel BuildAiModel(int id = 1, string name = "gpt-4o", int typeId = 2) => new()
	{
		Id = id,
		Name = name,
		TypeId = typeId,
		IsActive = true,
		SortOrder = 0,
		CreatedAt = DateTime.UtcNow,
		Type = new AiModelType { Id = typeId, Name = "Chat" }
	};

	private static UpdateAiModelCommand BuildCommand(
		int id = 1,
		string name = "gpt-4o",
		int typeId = 2,
		int sortOrder = 1,
		bool isActive = true) =>
		new() { Id = id, Name = name, TypeId = typeId, SortOrder = sortOrder, IsActive = isActive };
}