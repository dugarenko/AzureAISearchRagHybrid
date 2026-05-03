using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class RagSettingsRepositoryTests : RepositoryTestBase
{
	private readonly RagSettingsRepository _repo;

	public RagSettingsRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new RagSettingsRepository(Db, Localizer);
	}

	private async Task<(AiModel EmbModel, AiModel ChatModel, SearchIndex Index)> SeedDependenciesAsync()
	{
		var embType = new AiModelType { Name = $"Emb-{Guid.NewGuid():N}" };
		var chatType = new AiModelType { Name = $"Chat-{Guid.NewGuid():N}" };
		Db.AiModelTypes.AddRange(embType, chatType);
		await Db.SaveChangesAsync();

		var embModel = new AiModel { Name = $"emb-{Guid.NewGuid():N}", TypeId = embType.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
		var chatModel = new AiModel { Name = $"chat-{Guid.NewGuid():N}", TypeId = chatType.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
		Db.AiModels.AddRange(embModel, chatModel);

		var idx = new SearchIndex { Name = $"idx-{Guid.NewGuid():N}", IsActive = true, IndexSchema = "{}", CreatedAt = DateTime.UtcNow, CreatedBy = "test" };
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		return (embModel, chatModel, idx);
	}

	private static RagSetting NewRagSetting(string name, int embId, int chatId, int idxId, bool isDefault = false)
	{
		return new RagSetting
		{
			Name = name,
			EmbeddingModelId = embId,
			ChatModelId = chatId,
			SearchIndexId = idxId,
			IsDefault = isDefault,
			ChunkSize = 512,
			ChunkOverlap = 50,
			TopK = 5,
			Temperature = 0.7m,
			MaxTokens = 1000,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
