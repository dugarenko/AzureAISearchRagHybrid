using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class SourceDocumentRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsDocument()
	{
		var ds = await SeedDataSourceAsync("sd-ds-getbyid");
		var doc = NewDoc(ds.Id, "ext-1", "Doc One");
		Db.SourceDocuments.Add(doc);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(doc.Id);

		result.Should().NotBeNull();
		result!.Title.Should().Be("Doc One");
	}

	[Fact]
	public async Task GetByExternalIdAsync_ExistingExternalId_ReturnsDocument()
	{
		var ds = await SeedDataSourceAsync("sd-ds-extid");
		Db.SourceDocuments.Add(NewDoc(ds.Id, "ext-unique", "Ext Doc"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByExternalIdAsync(ds.Id, "ext-unique");

		result.Should().NotBeNull();
		result!.ExternalId.Should().Be("ext-unique");
	}

	[Fact]
	public async Task GetAllAsync_DefaultFilter_ReturnsOnlyActiveDocuments()
	{
		var ds = await SeedDataSourceAsync("sd-ds-all");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "active-ext", "Active", isActive: true),
			NewDoc(ds.Id, "inactive-ext", "Inactive", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50);

		result.Items.Should().Contain(x => x.Title == "Active");
		result.Items.Should().NotContain(x => x.Title == "Inactive");
	}

	[Fact]
	public async Task GetAllAsync_IncludeInactive_ReturnsAll()
	{
		var ds = await SeedDataSourceAsync("sd-ds-all-incl");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "a-ext", "A Doc", isActive: true),
			NewDoc(ds.Id, "b-ext", "B Doc", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50, includeInactive: true);

		result.Items.Should().Contain(x => x.Title == "A Doc");
		result.Items.Should().Contain(x => x.Title == "B Doc");
	}

	[Fact]
	public async Task GetByDataSourceIdAsync_WithStatusFilter_ReturnsOnlyMatchingStatus()
	{
		var ds = await SeedDataSourceAsync("sd-ds-bydatasource");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "pend-ext", "Pending Doc", SourceDocumentStatus.Pending),
			NewDoc(ds.Id, "index-ext", "Indexed Doc", SourceDocumentStatus.Indexed));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByDataSourceIdAsync(ds.Id, page: 1, pageSize: 50, status: SourceDocumentStatus.Pending);

		result.Items.Should().HaveCount(1);
		result.Items[0].Title.Should().Be("Pending Doc");
	}

	[Fact]
	public async Task GetByStatusAsync_ReturnsOnlyDocumentsWithGivenStatus()
	{
		var ds = await SeedDataSourceAsync("sd-ds-bystatus");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "s-pending", "Status Pending", SourceDocumentStatus.Pending),
			NewDoc(ds.Id, "s-indexed", "Status Indexed", SourceDocumentStatus.Indexed));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByStatusAsync(SourceDocumentStatus.Pending);

		result.Should().Contain(x => x.Title == "Status Pending");
		result.Should().NotContain(x => x.Title == "Status Indexed");
	}

	[Fact]
	public async Task GetOutdatedAsync_ReturnsOnlyOutdatedDocuments()
	{
		var ds = await SeedDataSourceAsync("sd-ds-outdated");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "outdated-ext", "Outdated Doc", SourceDocumentStatus.Outdated),
			NewDoc(ds.Id, "indexed-ext", "Indexed Doc", SourceDocumentStatus.Indexed));
		await Db.SaveChangesAsync();

		var result = await _repo.GetOutdatedAsync(ds.Id);

		result.Should().HaveCount(1);
		result[0].Title.Should().Be("Outdated Doc");
	}

	[Fact]
	public async Task ExternalIdExistsAsync_ExistingExternalId_ReturnsTrue()
	{
		var ds = await SeedDataSourceAsync("sd-ds-extexists");
		Db.SourceDocuments.Add(NewDoc(ds.Id, "known-ext", "Known"));
		await Db.SaveChangesAsync();

		var result = await _repo.ExternalIdExistsAsync(ds.Id, "known-ext");

		result.Should().BeTrue();
	}

	[Fact]
	public async Task GetStatusSummaryAsync_ReturnsCorrectCountsPerStatus()
	{
		var ds = await SeedDataSourceAsync("sd-ds-summary");
		Db.SourceDocuments.AddRange(
			NewDoc(ds.Id, "sum-1", "S1", SourceDocumentStatus.Indexed),
			NewDoc(ds.Id, "sum-2", "S2", SourceDocumentStatus.Indexed),
			NewDoc(ds.Id, "sum-3", "S3", SourceDocumentStatus.Pending));
		await Db.SaveChangesAsync();

		var result = await _repo.GetStatusSummaryAsync(ds.Id);

		result[SourceDocumentStatus.Indexed].Should().Be(2);
		result[SourceDocumentStatus.Pending].Should().Be(1);
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsDocument()
	{
		var ds = await SeedDataSourceAsync("sd-ds-add");
		var doc = NewDoc(ds.Id, "new-ext", "New Doc");

		await _repo.AddAsync(doc);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(doc.Id);
		stored.Should().NotBeNull();
		stored!.Title.Should().Be("New Doc");
	}
}
