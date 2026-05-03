using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class CreateAiModelCommandHandlerTests
{
	private readonly Mock<IAiModelsRepository> _aiModelsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly CreateAiModelCommandHandler _handler;

	public CreateAiModelCommandHandlerTests()
	{
		_handler = new CreateAiModelCommandHandler(
			_aiModelsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static AiModel BuildAiModel(int id = 1, string name = "gpt-4o", int typeId = 2)
	{
		return new AiModel
		{
			Id = id,
			Name = name,
			TypeId = typeId,
			IsActive = true,
			SortOrder = 0,
			CreatedAt = DateTime.UtcNow,
			Type = new AiModelType { Id = typeId, Name = "Chat" }
		};
	}

	private static CreateAiModelCommand BuildCommand(
		string name = "gpt-4o",
		int typeId = 2,
		int sortOrder = 0,
		bool isActive = true)
	{
		return new CreateAiModelCommand { Name = name, TypeId = typeId, SortOrder = sortOrder, IsActive = isActive };
	}
}