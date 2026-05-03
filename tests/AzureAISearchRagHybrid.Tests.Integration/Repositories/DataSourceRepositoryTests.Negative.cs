using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DataSourceRepositoryTests : RepositoryTestBase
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
		var result = await _repo.GetByNameAsync("no-such-ds");

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetAllAsync_DefaultFilter_ReturnsOnlyActiveNonDeleted()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		Db.DataSources.AddRange(
			NewDataSource("active-ds", type.Id, isActive: true),
			NewDataSource("inactive-ds", type.Id, isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50);

		result.Items.Should().Contain(x => x.Name == "active-ds");
		result.Items.Should().NotContain(x => x.Name == "inactive-ds");
	}

	[Fact]
	public async Task GetAllAsync_IncludeInactive_ReturnsAllNonDeleted()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		Db.DataSources.AddRange(
			NewDataSource("active2-ds", type.Id, isActive: true),
			NewDataSource("inactive2-ds", type.Id, isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50, includeInactive: true);

		result.Items.Should().Contain(x => x.Name == "active2-ds");
		result.Items.Should().Contain(x => x.Name == "inactive2-ds");
	}

	[Fact]
	public async Task NameExistsAsync_NonExistingName_ReturnsFalse()
	{
		var result = await _repo.NameExistsAsync("no-such-name");

		result.Should().BeFalse();
	}

	[Fact]
	public async Task DeleteAsync_SetsIsDeletedAndIsActiveFalse()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		var ds = NewDataSource("soft-del-ds", type.Id);
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(ds.Id);
		await _repo.SaveChangesAsync();

		var stored = await Db.DataSources.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == ds.Id);
		stored!.IsDeleted.Should().BeTrue();
		stored.IsActive.Should().BeFalse();
	}
}
