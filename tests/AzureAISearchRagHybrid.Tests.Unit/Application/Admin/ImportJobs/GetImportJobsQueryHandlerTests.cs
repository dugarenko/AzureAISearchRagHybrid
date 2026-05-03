using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class GetImportJobsQueryHandlerTests
{
	private readonly Mock<IImportJobRepository> _importJobsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetImportJobsQueryHandler _handler;

	public GetImportJobsQueryHandlerTests()
	{
		_handler = new GetImportJobsQueryHandler(_importJobsMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static ImportJob BuildJob(int id = 1, int dataSourceId = 1) => new()
	{
		Id = id,
		DataSourceId = dataSourceId,
		Status = 0,
		TotalItems = 10,
		ProcessedItems = 5,
		FailedItems = 0,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin",
		DataSource = new DataSource
		{
			Id = dataSourceId,
			Name = "TestSource",
			IsActive = true,
			DataSourceTypeId = 1,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "admin",
			DataSourceType = new DataSourceType { Id = 1, Name = "Manual", DisplayName = "Manual", IsActive = true }
		}
	};
}
