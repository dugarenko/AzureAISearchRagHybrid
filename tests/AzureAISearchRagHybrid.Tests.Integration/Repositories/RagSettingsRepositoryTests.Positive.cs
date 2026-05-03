using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class RagSettingsRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsSettingWithNavigationProperties()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		var setting = NewRagSetting("get-by-id", emb.Id, chat.Id, idx.Id);
		Db.RagSettings.Add(setting);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(setting.Id);

		result.Should().NotBeNull();
		result!.EmbeddingModel.Should().NotBeNull();
		result.ChatModel.Should().NotBeNull();
		result.SearchIndex.Should().NotBeNull();
	}

	[Fact]
	public async Task GetByNameAsync_ExistingName_ReturnsSetting()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		Db.RagSettings.Add(NewRagSetting("named-rag", emb.Id, chat.Id, idx.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByNameAsync("named-rag");

		result.Should().NotBeNull();
	}

	[Fact]
	public async Task GetDefaultAsync_ReturnsSettingMarkedAsDefault()
	{
		// Clear any existing defaults from seed data
		var existingDefaults = await Db.RagSettings.Where(x => x.IsDefault).ToListAsync();
		foreach (var setting in existingDefaults)
			setting.IsDefault = false;
		await Db.SaveChangesAsync();

		var (emb, chat, idx) = await SeedDependenciesAsync();
		Db.RagSettings.AddRange(
			NewRagSetting("non-default", emb.Id, chat.Id, idx.Id, isDefault: false),
			NewRagSetting("is-default", emb.Id, chat.Id, idx.Id, isDefault: true));
		await Db.SaveChangesAsync();

		var result = await _repo.GetDefaultAsync();

		result.Should().NotBeNull();
		result!.Name.Should().Be("is-default");
	}

	[Fact]
	public async Task GetAllAsync_ReturnsPagedResultsOrderedByName()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		Db.RagSettings.AddRange(
			NewRagSetting("zzz-rag", emb.Id, chat.Id, idx.Id),
			NewRagSetting("aaa-rag", emb.Id, chat.Id, idx.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50);

		result.Items.Should().NotBeEmpty();
		var inserted = result.Items.Where(x => x.Name is "aaa-rag" or "zzz-rag").ToList();
		inserted.Select(x => x.Name).Should().ContainInOrder("aaa-rag", "zzz-rag");
	}

	[Fact]
	public async Task NameExistsAsync_ExistingName_ReturnsTrue()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		Db.RagSettings.Add(NewRagSetting("exists-rag", emb.Id, chat.Id, idx.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.NameExistsAsync("exists-rag");

		result.Should().BeTrue();
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsSetting()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		var setting = NewRagSetting("persisted-rag", emb.Id, chat.Id, idx.Id);

		await _repo.AddAsync(setting);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(setting.Id);
		stored.Should().NotBeNull();
		stored!.Name.Should().Be("persisted-rag");
	}
}
