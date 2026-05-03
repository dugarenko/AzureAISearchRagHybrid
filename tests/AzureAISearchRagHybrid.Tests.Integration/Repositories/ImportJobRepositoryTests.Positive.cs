using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ImportJobRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsJobWithDataSource()
	{
		var ds = await SeedDataSourceAsync("job-ds-getbyid");
		var job = NewJob(ds.Id);
		Db.ImportJobs.Add(job);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(job.Id);

		result.Should().NotBeNull();
		result!.DataSource.Should().NotBeNull();
		result.DataSourceId.Should().Be(ds.Id);
	}

	[Fact]
	public async Task GetWithItemsAsync_LoadsJobItems()
	{
		var ds = await SeedDataSourceAsync("job-ds-withitems");
		var job = NewJob(ds.Id);
		Db.ImportJobs.Add(job);
		await Db.SaveChangesAsync();

		Db.ImportJobItems.Add(new ImportJobItem
		{
			ImportJobId = job.Id,
			ExternalId = "ext-1",
			Status = (int)ImportJobItemStatus.Pending,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		});
		await Db.SaveChangesAsync();

		var result = await _repo.GetWithItemsAsync(job.Id);

		result.Should().NotBeNull();
		result!.ImportJobItems.Should().HaveCount(1);
	}

	[Fact]
	public async Task GetAllAsync_ReturnsPagedResults()
	{
		var ds = await SeedDataSourceAsync("job-ds-all");
		for (var i = 0; i < 4; i++)
			Db.ImportJobs.Add(NewJob(ds.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 2);

		result.Items.Should().HaveCount(2);
		result.TotalCount.Should().BeGreaterThanOrEqualTo(4);
	}

	[Fact]
	public async Task GetByStatusAsync_ReturnsOnlyMatchingStatus()
	{
		var ds = await SeedDataSourceAsync("job-ds-bystatus");
		Db.ImportJobs.AddRange(
			NewJob(ds.Id, ImportJobStatus.Pending),
			NewJob(ds.Id, ImportJobStatus.Running),
			NewJob(ds.Id, ImportJobStatus.Pending));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByStatusAsync(ImportJobStatus.Pending, page: 1, pageSize: 50);

		result.Items.Should().OnlyContain(x => x.Status == (int)ImportJobStatus.Pending);
		result.Items.Should().HaveCountGreaterThanOrEqualTo(2);
	}

	[Fact]
	public async Task GetByDataSourceIdAsync_ReturnsOnlyJobsForDataSource()
	{
		var ds1 = await SeedDataSourceAsync("job-ds-src1");
		var ds2 = await SeedDataSourceAsync("job-ds-src2");
		Db.ImportJobs.AddRange(NewJob(ds1.Id), NewJob(ds1.Id), NewJob(ds2.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByDataSourceIdAsync(ds1.Id, page: 1, pageSize: 50);

		result.Items.Should().OnlyContain(x => x.DataSourceId == ds1.Id);
		result.Items.Should().HaveCount(2);
	}

	[Fact]
	public async Task GetLatestByDataSourceIdAsync_ReturnsNewestJob()
	{
		var ds = await SeedDataSourceAsync("job-ds-latest");
		var old = NewJob(ds.Id);
		old.CreatedAt = DateTime.UtcNow.AddHours(-1);
		var recent = NewJob(ds.Id);
		recent.CreatedAt = DateTime.UtcNow;
		Db.ImportJobs.AddRange(old, recent);
		await Db.SaveChangesAsync();

		var result = await _repo.GetLatestByDataSourceIdAsync(ds.Id);

		result.Should().NotBeNull();
		result!.Id.Should().Be(recent.Id);
	}

	[Fact]
	public async Task GetRunningJobsAsync_ReturnsOnlyRunningJobs()
	{
		var ds = await SeedDataSourceAsync("job-ds-running");
		Db.ImportJobs.AddRange(
			NewJob(ds.Id, ImportJobStatus.Running),
			NewJob(ds.Id, ImportJobStatus.Pending));
		await Db.SaveChangesAsync();

		var result = await _repo.GetRunningJobsAsync();

		result.Should().OnlyContain(x => x.Status == (int)ImportJobStatus.Running);
	}

	[Fact]
	public async Task GetPendingJobsAsync_ReturnsOnlyPendingJobsOrderedByCreatedAt()
	{
		var ds = await SeedDataSourceAsync("job-ds-pending");
		var first = NewJob(ds.Id, ImportJobStatus.Pending);
		first.CreatedAt = DateTime.UtcNow.AddMinutes(-5);
		var second = NewJob(ds.Id, ImportJobStatus.Pending);
		second.CreatedAt = DateTime.UtcNow;
		Db.ImportJobs.AddRange(first, second);
		await Db.SaveChangesAsync();

		var result = await _repo.GetPendingJobsAsync();

		result.Should().OnlyContain(x => x.Status == (int)ImportJobStatus.Pending);
		var inserted = result.Where(x => x.DataSourceId == ds.Id).ToList();
		inserted[0].Id.Should().Be(first.Id);
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsJob()
	{
		var ds = await SeedDataSourceAsync("job-ds-persist");
		var job = NewJob(ds.Id);

		await _repo.AddAsync(job);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(job.Id);
		stored.Should().NotBeNull();
		stored!.DataSourceId.Should().Be(ds.Id);
	}

	[Fact]
	public async Task GetItemsByJobIdAsync_WithStatusFilter_ReturnsOnlyMatchingItems()
	{
		var ds = await SeedDataSourceAsync("job-ds-items");
		var job = NewJob(ds.Id);
		Db.ImportJobs.Add(job);
		await Db.SaveChangesAsync();

		Db.ImportJobItems.AddRange(
			new ImportJobItem { ImportJobId = job.Id, ExternalId = "a", Status = (int)ImportJobItemStatus.Pending, CreatedAt = DateTime.UtcNow, CreatedBy = "test" },
			new ImportJobItem { ImportJobId = job.Id, ExternalId = "b", Status = (int)ImportJobItemStatus.Completed, CreatedAt = DateTime.UtcNow, CreatedBy = "test" });
		await Db.SaveChangesAsync();

		var result = await _repo.GetItemsByJobIdAsync(job.Id, page: 1, pageSize: 50, status: ImportJobItemStatus.Pending);

		result.Items.Should().HaveCount(1);
		result.Items[0].ExternalId.Should().Be("a");
	}
}
