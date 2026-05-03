using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class StartImportJobCommandHandlerTests
{
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<IImportJobRepository> _importJobsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly StartImportJobCommandHandler _handler;

	public StartImportJobCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_handler = new StartImportJobCommandHandler(
			_dataSourcesMock.Object,
			_importJobsMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static DataSource BuildActiveDataSource(int id = 1) => new()
	{
		Id = id,
		Name = "DS1",
		DataSourceTypeId = 1,
		IsActive = true,
		IsDeleted = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system",
		DataSourceType = new DataSourceType { Id = 1, Name = "Manual", DisplayName = "Manual" }
	};
}
