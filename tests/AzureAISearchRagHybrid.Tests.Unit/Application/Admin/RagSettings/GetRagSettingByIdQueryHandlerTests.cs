using AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class GetRagSettingByIdQueryHandlerTests
{
	private readonly Mock<IRagSettingsRepository> _ragSettingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetRagSettingByIdQueryHandler _handler;

	public GetRagSettingByIdQueryHandlerTests()
	{
		_handler = new GetRagSettingByIdQueryHandler(
			_ragSettingsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static RagSetting BuildRagSetting(int id = 1, string name = "My RAG") => new()
	{
		Id = id,
		Name = name,
		ChunkSize = 800,
		ChunkOverlap = 100,
		TopK = 5,
		Temperature = 0.7m,
		MaxTokens = 2000,
		EmbeddingModelId = 1,
		ChatModelId = 2,
		SearchIndexId = 1,
		IsDefault = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin",
		EmbeddingModel = new AiModel { Id = 1, Name = "embed", TypeId = 1, Type = new AiModelType { Id = 1, Name = "Embedding" } },
		ChatModel = new AiModel { Id = 2, Name = "gpt-4o", TypeId = 2, Type = new AiModelType { Id = 2, Name = "Chat" } },
		SearchIndex = new SearchIndex { Id = 1, Name = "my-index", IndexSchema = "{}", CreatedAt = DateTime.UtcNow, CreatedBy = "admin" }
	};
}
