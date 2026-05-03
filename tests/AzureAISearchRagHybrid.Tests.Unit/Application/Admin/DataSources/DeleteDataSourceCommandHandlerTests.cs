using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class DeleteDataSourceCommandHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly DeleteDataSourceCommandHandler _handler;

	public DeleteDataSourceCommandHandlerTests()
	{
		_handler = new DeleteDataSourceCommandHandler(
			_dataSourcesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}
}
