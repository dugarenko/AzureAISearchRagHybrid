using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class UpdateRagSettingsCommandHandlerTests
{
	private readonly Mock<IRagSettingsRepository> _ragSettingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdateRagSettingsCommandHandler _handler;

	public UpdateRagSettingsCommandHandlerTests()
	{
		_handler = new UpdateRagSettingsCommandHandler(
			_ragSettingsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static RagSetting BuildRagSetting(int id = 1, string name = "Old RAG", bool isDefault = false) => new()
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
		IsDefault = isDefault,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin@test.com",
		EmbeddingModel = new AiModel { Id = 1, Name = "embed", TypeId = 1, Type = new AiModelType { Id = 1, Name = "Embedding" } },
		ChatModel = new AiModel { Id = 2, Name = "gpt-4o", TypeId = 2, Type = new AiModelType { Id = 2, Name = "Chat" } },
		SearchIndex = new SearchIndex { Id = 1, Name = "my-index", IndexSchema = "{}", CreatedAt = DateTime.UtcNow, CreatedBy = "admin" }
	};

	private static UpdateRagSettingsCommand BuildCommand(
		int id = 1,
		string name = "Old RAG",
		bool isDefault = false) => new()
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
			IsDefault = isDefault
		};
}
