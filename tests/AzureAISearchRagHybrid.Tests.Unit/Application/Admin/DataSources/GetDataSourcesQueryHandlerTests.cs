using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class GetDataSourcesQueryHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetDataSourcesQueryHandler _handler;

	public GetDataSourcesQueryHandlerTests()
	{
		_handler = new GetDataSourcesQueryHandler(_dataSourcesMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static DataSource BuildDataSource(int id, string name = "DS") => new()
	{
		Id = id,
		Name = name,
		IsActive = true,
		IsDeleted = false,
		DataSourceTypeId = 1,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin",
		DataSourceType = new DataSourceType { Id = 1, Name = "Manual", DisplayName = "Manual Upload", IsActive = true }
	};
}
