using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class RagSettingsRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByNameAsync_NonExistingName_ReturnsNull()
	{
		var result = await _repo.GetByNameAsync("no-such-rag");

		result.Should().BeNull();
	}

	[Fact]
	public async Task NameExistsAsync_NonExistingName_ReturnsFalse()
	{
		var result = await _repo.NameExistsAsync("no-such-rag-name");

		result.Should().BeFalse();
	}

	[Fact]
	public async Task DeleteAsync_RemovesSettingFromDatabase()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		var setting = NewRagSetting("delete-rag", emb.Id, chat.Id, idx.Id);
		Db.RagSettings.Add(setting);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(setting.Id);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(setting.Id);
		stored.Should().BeNull();
	}

	[Fact]
	public async Task SetDefaultAsync_SetsOnlyTargetAsDefault()
	{
		var (emb, chat, idx) = await SeedDependenciesAsync();
		var s1 = NewRagSetting("setdef-1", emb.Id, chat.Id, idx.Id, isDefault: true);
		var s2 = NewRagSetting("setdef-2", emb.Id, chat.Id, idx.Id, isDefault: false);
		Db.RagSettings.AddRange(s1, s2);
		await Db.SaveChangesAsync();

		await _repo.SetDefaultAsync(s2.Id);
		await _repo.SaveChangesAsync();

		var stored1 = await Db.RagSettings.FindAsync(s1.Id);
		var stored2 = await Db.RagSettings.FindAsync(s2.Id);
		stored1!.IsDefault.Should().BeFalse();
		stored2!.IsDefault.Should().BeTrue();
	}
}
