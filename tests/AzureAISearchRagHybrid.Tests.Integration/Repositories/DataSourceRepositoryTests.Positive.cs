using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DataSourceRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsDataSourceWithType()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		var ds = NewDataSource("ds-byid", type.Id);
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(ds.Id);

		result.Should().NotBeNull();
		result!.Name.Should().Be("ds-byid");
		result.DataSourceType.Should().NotBeNull();
	}

	[Fact]
	public async Task GetByNameAsync_ExistingName_ReturnsDataSource()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		Db.DataSources.Add(NewDataSource("named-ds", type.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByNameAsync("named-ds");

		result.Should().NotBeNull();
	}

	[Fact]
	public async Task NameExistsAsync_ExistingName_ReturnsTrue()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		Db.DataSources.Add(NewDataSource("name-exists", type.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.NameExistsAsync("name-exists");

		result.Should().BeTrue();
	}

	[Fact]
	public async Task ExistsAsync_ExistingId_ReturnsTrue()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		var ds = NewDataSource("exists-ds", type.Id);
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();

		var result = await _repo.ExistsAsync(ds.Id);

		result.Should().BeTrue();
	}

	[Fact]
	public async Task GetByTypeNameAsync_ReturnsDataSourcesMatchingTypeName()
	{
		var typeName = $"TypeFilter-{Guid.NewGuid():N}";
		var type = await SeedTypeAsync(typeName);
		var other = await SeedTypeAsync($"Other-{Guid.NewGuid():N}");
		Db.DataSources.AddRange(
			NewDataSource("match-ds", type.Id),
			NewDataSource("nomatch-ds", other.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByTypeNameAsync(typeName);

		result.Should().Contain(x => x.Name == "match-ds");
		result.Should().NotContain(x => x.Name == "nomatch-ds");
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsDataSource()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		var ds = NewDataSource("persisted-ds", type.Id);

		await _repo.AddAsync(ds);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(ds.Id);
		stored.Should().NotBeNull();
		stored!.Name.Should().Be("persisted-ds");
	}

	[Fact]
	public async Task GetDocumentCountAsync_ReturnsCorrectCount()
	{
		var type = await SeedTypeAsync($"DSType-{Guid.NewGuid():N}");
		var ds = NewDataSource("doccount-ds", type.Id);
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();

		Db.SourceDocuments.AddRange(
			new SourceDocument { DataSourceId = ds.Id, ExternalId = "e1", Title = "Doc1", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "test" },
			new SourceDocument { DataSourceId = ds.Id, ExternalId = "e2", Title = "Doc2", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "test" });
		await Db.SaveChangesAsync();

		var count = await _repo.GetDocumentCountAsync(ds.Id);

		count.Should().Be(2);
	}
}
