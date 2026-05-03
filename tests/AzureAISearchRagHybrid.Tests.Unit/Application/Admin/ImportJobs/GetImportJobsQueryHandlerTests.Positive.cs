using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class GetImportJobsQueryHandlerTests
{
	[Fact]
	public async Task Handle_NoFilter_ShouldCallGetAllAsync()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetAllAsync(1, 20, default))
			.ReturnsAsync(PagedResult<ImportJob>.Empty());

		var result = await _handler.Handle(new GetImportJobsQuery(), default);

		result.IsSuccess.Should().BeTrue();
		_importJobsMock.Verify(r => r.GetAllAsync(1, 20, default), Times.Once);
	}

	[Fact]
	public async Task Handle_WithDataSourceId_ShouldCallGetByDataSourceIdAsync()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetByDataSourceIdAsync(5, 1, 20, default))
			.ReturnsAsync(new PagedResult<ImportJob>(new[] { BuildJob(1, 5) }, 1, 1, 20));

		var result = await _handler.Handle(new GetImportJobsQuery { DataSourceId = 5 }, default);

		result.IsSuccess.Should().BeTrue();
		_importJobsMock.Verify(r => r.GetByDataSourceIdAsync(5, 1, 20, default), Times.Once);
	}

	[Fact]
	public async Task Handle_WithStatus_ShouldCallGetByStatusAsync()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetByStatusAsync(ImportJobStatus.Running, 1, 20, default))
			.ReturnsAsync(PagedResult<ImportJob>.Empty());

		var result = await _handler.Handle(new GetImportJobsQuery { Status = ImportJobStatus.Running }, default);

		result.IsSuccess.Should().BeTrue();
		_importJobsMock.Verify(r => r.GetByStatusAsync(ImportJobStatus.Running, 1, 20, default), Times.Once);
	}

	[Fact]
	public async Task Handle_DataSourceIdTakesPrecedenceOverStatus_ShouldCallGetByDataSourceIdAsync()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetByDataSourceIdAsync(3, 1, 20, default))
			.ReturnsAsync(PagedResult<ImportJob>.Empty());

		var result = await _handler.Handle(
			new GetImportJobsQuery { DataSourceId = 3, Status = ImportJobStatus.Completed }, default);

		result.IsSuccess.Should().BeTrue();
		_importJobsMock.Verify(r => r.GetByDataSourceIdAsync(3, 1, 20, default), Times.Once);
		_importJobsMock.Verify(r => r.GetByStatusAsync(It.IsAny<ImportJobStatus>(), It.IsAny<int>(), It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_JobsExist_ShouldReturnMappedDtos()
	{
		SetupAdminUser();
		var paged = new PagedResult<ImportJob>(new[] { BuildJob(1), BuildJob(2) }, 2, 1, 20);
		_importJobsMock.Setup(r => r.GetAllAsync(1, 20, default)).ReturnsAsync(paged);

		var result = await _handler.Handle(new GetImportJobsQuery(), default);

		result.Value.Items.Should().HaveCount(2);
	}
}
