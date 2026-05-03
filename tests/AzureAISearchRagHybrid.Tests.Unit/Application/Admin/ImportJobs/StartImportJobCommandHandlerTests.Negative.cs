using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class StartImportJobCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_AuthenticatedNotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_DataSourceNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DataSource?)null);

		var result = await _handler.Handle(new StartImportJobCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedDataSource_ShouldReturnNotFound()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		ds.IsDeleted = true;
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_InactiveDataSource_ShouldReturnConflict()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		ds.IsActive = false;
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("DataSource.Inactive");
	}

	[Fact]
	public async Task Handle_AlreadyRunningJob_ShouldReturnConflict()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		var runningJob = new ImportJob { Id = 5, DataSourceId = 1, Status = (int)ImportJobStatus.Running };

		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default))
			.ReturnsAsync(new List<ImportJob> { runningJob }.AsReadOnly());

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("ImportJob.AlreadyRunning");
	}

	[Fact]
	public async Task Handle_MultipleRunningJobs_ShouldReturnConflict()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		var jobs = new List<ImportJob>
		{
			new ImportJob { Id = 5, DataSourceId = 1, Status = (int)ImportJobStatus.Running },
			new ImportJob { Id = 6, DataSourceId = 1, Status = (int)ImportJobStatus.Running }
		};

		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_importJobsMock.Setup(r => r.GetRunningJobsAsync(default)).ReturnsAsync(jobs.AsReadOnly());

		var result = await _handler.Handle(new StartImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_InactiveDataSource_ShouldNotCallAddAsync()
	{
		SetupAdminUser();
		var ds = BuildActiveDataSource(id: 1);
		ds.IsActive = false;
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);

		await _handler.Handle(new StartImportJobCommand(1), default);

		_importJobsMock.Verify(r => r.AddAsync(It.IsAny<ImportJob>(), default), Times.Never);
	}
}
