using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DocumentUploadRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsUploadWithUser()
	{
		var user = await SeedUserAsync($"upload-getbyid@test.local");
		var upload = NewUpload(user.Id);
		Db.DocumentUploads.Add(upload);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(upload.Id);

		result.Should().NotBeNull();
		result!.UploadedByUser.Should().NotBeNull();
		result.UploadedByUserId.Should().Be(user.Id);
	}

	[Fact]
	public async Task GetByUserIdAsync_ReturnsOnlyUploadsForUser()
	{
		var user1 = await SeedUserAsync($"upload-user1@test.local");
		var user2 = await SeedUserAsync($"upload-user2@test.local");
		Db.DocumentUploads.AddRange(
			NewUpload(user1.Id),
			NewUpload(user1.Id),
			NewUpload(user2.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByUserIdAsync(user1.Id, page: 1, pageSize: 50);

		result.Items.Should().HaveCount(2);
		result.Items.Should().OnlyContain(x => x.UploadedByUserId == user1.Id);
	}

	[Fact]
	public async Task GetByUserIdAsync_PaginatesCorrectly()
	{
		var user = await SeedUserAsync($"upload-page@test.local");
		for (var i = 0; i < 5; i++)
			Db.DocumentUploads.Add(NewUpload(user.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByUserIdAsync(user.Id, page: 1, pageSize: 2);

		result.Items.Should().HaveCount(2);
		result.TotalCount.Should().BeGreaterThanOrEqualTo(5);
	}

	[Fact]
	public async Task GetByStatusAsync_ReturnsOnlyUploadsWithMatchingStatus()
	{
		var user = await SeedUserAsync($"upload-status@test.local");
		Db.DocumentUploads.AddRange(
			NewUpload(user.Id, DocumentUploadStatus.AwaitingReview),
			NewUpload(user.Id, DocumentUploadStatus.Approved),
			NewUpload(user.Id, DocumentUploadStatus.AwaitingReview));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByStatusAsync(DocumentUploadStatus.AwaitingReview, page: 1, pageSize: 50);

		result.Items.Should().OnlyContain(x => x.Status == (int)DocumentUploadStatus.AwaitingReview);
		result.Items.Should().HaveCountGreaterThanOrEqualTo(2);
	}

	[Fact]
	public async Task GetBySourceDocumentIdAsync_ExistingSourceDocument_ReturnsUpload()
	{
		var user = await SeedUserAsync($"upload-srcdoc@test.local");

		var dsType = new DataSourceType { Name = $"DST-{Guid.NewGuid():N}", DisplayName = "T", IsActive = true };
		Db.DataSourceTypes.Add(dsType);
		await Db.SaveChangesAsync();

		var ds = new DataSource { Name = $"DS-{Guid.NewGuid():N}", DataSourceTypeId = dsType.Id, IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "test" };
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();

		var srcDoc = new SourceDocument { DataSourceId = ds.Id, ExternalId = $"ext-{Guid.NewGuid():N}", Title = "Src", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "test" };
		Db.SourceDocuments.Add(srcDoc);
		await Db.SaveChangesAsync();

		var upload = NewUpload(user.Id, DocumentUploadStatus.Indexed);
		upload.SourceDocumentId = srcDoc.Id;
		Db.DocumentUploads.Add(upload);
		await Db.SaveChangesAsync();

		var result = await _repo.GetBySourceDocumentIdAsync(srcDoc.Id);

		result.Should().NotBeNull();
		result!.SourceDocumentId.Should().Be(srcDoc.Id);
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsUpload()
	{
		var user = await SeedUserAsync($"upload-add@test.local");
		var upload = NewUpload(user.Id);

		await _repo.AddAsync(upload);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(upload.Id);
		stored.Should().NotBeNull();
		stored!.FileName.Should().Be("document.pdf");
	}

	[Fact]
	public async Task UpdateAsync_ChangesArePersisted()
	{
		var user = await SeedUserAsync($"upload-update@test.local");
		var upload = NewUpload(user.Id, DocumentUploadStatus.AwaitingReview);
		Db.DocumentUploads.Add(upload);
		await Db.SaveChangesAsync();

		upload.Status = (int)DocumentUploadStatus.Approved;
		await _repo.UpdateAsync(upload);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(upload.Id);
		stored!.Status.Should().Be((int)DocumentUploadStatus.Approved);
	}
}
