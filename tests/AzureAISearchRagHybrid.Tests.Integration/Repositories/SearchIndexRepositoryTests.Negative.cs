using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class SearchIndexRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task NameExistsAsync_WithExcludeId_ExcludesSelf()
	{
		var idx = NewIndex("excl-idx");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		var result = await _repo.NameExistsAsync("excl-idx", idx.Id);

		result.Should().BeFalse();
	}

	[Fact]
	public async Task UpdateAsync_ChangesArePersisted()
	{
		var idx = NewIndex("update-idx");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		idx.IsActive = false;
		await _repo.UpdateAsync(idx);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(idx.Id);
		stored!.IsActive.Should().BeFalse();
	}

	[Fact]
	public async Task DeleteAsync_RemovesIndexFromDatabase()
	{
		var idx = NewIndex("delete-idx");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(idx.Id);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(idx.Id);
		stored.Should().BeNull();
	}

	[Fact]
	public async Task IsUsedByRagSettingsAsync_WhenNotUsed_ReturnsFalse()
	{
		var idx = NewIndex("unused-idx");
		Db.SearchIndexes.Add(idx);
		await Db.SaveChangesAsync();

		var result = await _repo.IsUsedByRagSettingsAsync(idx.Id);

		result.Should().BeFalse();
	}
}
