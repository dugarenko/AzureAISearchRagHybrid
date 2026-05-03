using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class CancelImportJobCommandHandlerTests
{
	[Fact]
	public async Task Handle_RunningJobAsAdmin_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var job = BuildRunningJob();
		_importJobRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(job);
		_importJobRepoMock.Setup(r => r.UpdateAsync(job, default)).Returns(Task.CompletedTask);
		_importJobRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new CancelImportJobCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_RunningJob_ShouldSetCancelledStatus()
	{
		SetupAdminUser();
		var job = BuildRunningJob();
		_importJobRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(job);
		_importJobRepoMock.Setup(r => r.UpdateAsync(job, default)).Returns(Task.CompletedTask);
		_importJobRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new CancelImportJobCommand(1), default);

		job.Status.Should().Be((int)ImportJobStatus.Cancelled);
	}

	[Fact]
	public async Task Handle_RunningJob_ShouldSetCompletedAt()
	{
		SetupAdminUser();
		var job = BuildRunningJob();
		_importJobRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(job);
		_importJobRepoMock.Setup(r => r.UpdateAsync(job, default)).Returns(Task.CompletedTask);
		_importJobRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new CancelImportJobCommand(1), default);

		job.CompletedAt.Should().BeOnOrAfter(before);
	}

	[Fact]
	public async Task Handle_RunningJob_ShouldCallSaveChanges()
	{
		SetupAdminUser();
		var job = BuildRunningJob();
		_importJobRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(job);
		_importJobRepoMock.Setup(r => r.UpdateAsync(job, default)).Returns(Task.CompletedTask);
		_importJobRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new CancelImportJobCommand(1), default);

		_importJobRepoMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
