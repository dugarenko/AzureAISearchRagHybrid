using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class StartImportJobCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminStartsJobForActiveDataSource_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);

		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default))
			.ReturnsAsync(new List<ImportJob>().AsReadOnly());
		_importJobsMock
			.Setup(r => r.AddAsync(It.IsAny<ImportJob>(), default))
			.ReturnsAsync((ImportJob j, CancellationToken _) => j);
		_importJobsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_JobCreated_ShouldHavePendingStatus()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		ImportJob? captured = null;

		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default))
			.ReturnsAsync(new List<ImportJob>().AsReadOnly());
		_importJobsMock
			.Setup(r => r.AddAsync(It.IsAny<ImportJob>(), default))
			.Callback<ImportJob, CancellationToken>((j, _) => captured = j)
			.ReturnsAsync((ImportJob j, CancellationToken _) => j);
		_importJobsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new StartImportJobCommand(1), default);

		captured!.Status.Should().Be((int)ImportJobStatus.Pending);
	}

	[Fact]
	public async Task Handle_JobCreated_ShouldSetDataSourceId()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 5);
		ImportJob? captured = null;

		_dataSourcesMock.Setup(r => r.GetByIdAsync(5, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default))
			.ReturnsAsync(new List<ImportJob>().AsReadOnly());
		_importJobsMock
			.Setup(r => r.AddAsync(It.IsAny<ImportJob>(), default))
			.Callback<ImportJob, CancellationToken>((j, _) => captured = j)
			.ReturnsAsync((ImportJob j, CancellationToken _) => j);
		_importJobsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new StartImportJobCommand(5), default);

		captured!.DataSourceId.Should().Be(5);
	}

	[Fact]
	public async Task Handle_JobCreated_ShouldSetCreatedByFromEmail()
	{
		SetupAdminUser("starter@test.com");
		var ds = BuildActiveDataSource(id: 1);
		ImportJob? captured = null;

		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default))
			.ReturnsAsync(new List<ImportJob>().AsReadOnly());
		_importJobsMock
			.Setup(r => r.AddAsync(It.IsAny<ImportJob>(), default))
			.Callback<ImportJob, CancellationToken>((j, _) => captured = j)
			.ReturnsAsync((ImportJob j, CancellationToken _) => j);
		_importJobsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new StartImportJobCommand(1), default);

		captured!.CreatedBy.Should().Be("starter@test.com");
	}
}
