using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ApplicationSettingRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByKeyAsync_NonExistingKey_ReturnsNull()
	{
		var result = await _repo.GetByKeyAsync("NoSuchKey");

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task UpdateAsync_ClearsDescription_IsPersistedAsNull()
	{
		var setting = NewSetting("desc.clear", "v", description: "Some desc");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		setting.Description = null;
		await _repo.UpdateAsync(setting);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdAsync(setting.Id);
		updated!.Description.Should().BeNull();
	}
}
