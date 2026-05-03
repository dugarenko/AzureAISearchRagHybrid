using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<IDataSourceTypeRepository> _dataSourceTypesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly CreateDataSourceCommandHandler _handler;

	public CreateDataSourceCommandHandlerTests()
	{
		_handler = new CreateDataSourceCommandHandler(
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

	private static DataSourceType BuildType(int id = 1) => new()
	{
		Id = id,
		Name = "Manual",
		DisplayName = "Manual upload",
		IsActive = true
	};

	private static CreateDataSourceCommand BuildCommand(
		string name = "  My DS  ",
		int typeId = 1) =>
		new(name, typeId, "Description", null, null);
}
