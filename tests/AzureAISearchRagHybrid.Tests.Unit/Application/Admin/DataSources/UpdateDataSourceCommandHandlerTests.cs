using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class UpdateDataSourceCommandHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<IDataSourceTypeRepository> _dataSourceTypesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdateDataSourceCommandHandler _handler;

	public UpdateDataSourceCommandHandlerTests()
	{
		_handler = new UpdateDataSourceCommandHandler(
			_dataSourcesMock.Object,
			_dataSourceTypesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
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

	private static DataSourceType BuildType(int id = 2) => new()
	{
		Id = id,
		Name = "Azure",
		DisplayName = "Azure Blob",
		IsActive = true,
		SortOrder = 1
	};

	private static UpdateDataSourceCommand BuildCommand(int id = 1, string name = "Updated DS", int typeId = 2) =>
		new(id, name, typeId, null, null, null, true);
}
