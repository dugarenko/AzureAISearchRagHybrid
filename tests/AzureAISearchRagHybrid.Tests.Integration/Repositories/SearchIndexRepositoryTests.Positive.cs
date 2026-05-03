using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class SearchIndexRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllAsync_ReturnsAllIndexesOrderedBySortOrderThenName()
	{
		Db.SearchIndexes.AddRange(
			NewIndex("gamma", sortOrder: 2),
			NewIndex("alpha", sortOrder: 1),
			NewIndex("beta", sortOrder: 1));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync();

		var inserted = result.Where(x => x.Name is "alpha" or "beta" or "gamma").ToList();
		inserted.Should().HaveCount(3);
		inserted.Select(x => x.Name).Should().ContainInOrder("alpha", "beta", "gamma");
	}

	[Fact]
	public async Task GetAllActiveAsync_ReturnsOnlyActiveIndexes()
	{
		Db.SearchIndexes.AddRange(
			NewIndex("active-idx", isActive: true),
			NewIndex("inactive-idx", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveAsync();

		result.Should().Contain(x => x.Name == "active-idx");
		result.Should().NotContain(x => x.Name == "inactive-idx");
	}

	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsIndex()
	{
		var idx = NewIndex("by-id-idx");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(idx.Id);

		result.Should().NotBeNull();
		result!.Name.Should().Be("by-id-idx");
	}

	[Fact]
	public async Task NameExistsAsync_ExistingName_ReturnsTrue()
	{
		Db.SearchIndexes.Add(NewIndex("exists-idx"));
		await Db.SaveChangesAsync();

		var result = await _repo.NameExistsAsync("exists-idx");

		result.Should().BeTrue();
	}

	[Fact]
	public async Task ExistsAsync_ExistingId_ReturnsTrue()
	{
		var idx = NewIndex("exist-check");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		var result = await _repo.ExistsAsync(idx.Id);

		result.Should().BeTrue();
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsIndex()
	{
		var idx = NewIndex("new-idx");

		await _repo.AddAsync(idx);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(idx.Id);
		stored.Should().NotBeNull();
		stored!.Name.Should().Be("new-idx");
	}

	[Fact]
	public async Task IsUsedByRagSettingsAsync_WhenUsed_ReturnsTrue()
	{
		var idx = NewIndex("used-idx");
		Db.SearchIndexes.Add(idx);

		var embType = new AiModelType { Name = $"Emb-{Guid.NewGuid():N}" };
		var chatType = new AiModelType { Name = $"Chat-{Guid.NewGuid():N}" };
		Db.AiModelTypes.AddRange(embType, chatType);
		await Db.SaveChangesAsync();

		var embModel = new AiModel { Name = "emb", TypeId = embType.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
		var chatModel = new AiModel { Name = "chat", TypeId = chatType.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
		Db.AiModels.AddRange(embModel, chatModel);
		await Db.SaveChangesAsync();

		var rag = new RagSetting
		{
			Name = $"rag-{Guid.NewGuid():N}",
			SearchIndexId = idx.Id,
			EmbeddingModelId = embModel.Id,
			ChatModelId = chatModel.Id,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
		Db.RagSettings.Add(rag);
		await Db.SaveChangesAsync();

		var result = await _repo.IsUsedByRagSettingsAsync(idx.Id);

		result.Should().BeTrue();
	}
}
