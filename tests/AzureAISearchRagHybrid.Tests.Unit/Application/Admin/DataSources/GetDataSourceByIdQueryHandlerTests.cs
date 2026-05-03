using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class GetDataSourceByIdQueryHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetDataSourceByIdQueryHandler _handler;

	public GetDataSourceByIdQueryHandlerTests()
	{
		_handler = new GetDataSourceByIdQueryHandler(_dataSourcesMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static DataSource BuildDataSource(int id = 1, string name = "DS", bool isDeleted = false) => new()
	{
		Id = id,
		Name = name,
		IsActive = true,
		IsDeleted = isDeleted,
		DataSourceTypeId = 1,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin",
		DataSourceType = new DataSourceType { Id = 1, Name = "Manual", DisplayName = "Manual Upload", IsActive = true }
	};
}
