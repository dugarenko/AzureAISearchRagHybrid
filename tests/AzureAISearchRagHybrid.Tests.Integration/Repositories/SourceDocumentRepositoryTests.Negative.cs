using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class SourceDocumentRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task ExternalIdExistsAsync_NonExistingExternalId_ReturnsFalse()
	{
		var ds = await SeedDataSourceAsync("sd-ds-extnotexists");
		await Db.SaveChangesAsync();

		var result = await _repo.ExternalIdExistsAsync(ds.Id, "unknown-ext");

		result.Should().BeFalse();
	}

	[Fact]
	public async Task DeleteAsync_SetsIsDeletedAndIsActiveFalse()
	{
		var ds = await SeedDataSourceAsync("sd-ds-del");
		var doc = NewDoc(ds.Id, "del-ext", "Del Doc");
		Db.SourceDocuments.Add(doc);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(doc.Id);
		await _repo.SaveChangesAsync();

		var stored = await Db.SourceDocuments.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == doc.Id);
		stored!.IsDeleted.Should().BeTrue();
		stored.IsActive.Should().BeFalse();
	}
}
