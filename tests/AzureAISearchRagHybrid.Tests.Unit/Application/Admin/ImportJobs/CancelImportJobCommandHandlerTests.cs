using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class CancelImportJobCommandHandlerTests
{
	private readonly Mock<IImportJobRepository> _importJobRepoMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly CancelImportJobCommandHandler _handler;

	public CancelImportJobCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_handler = new CancelImportJobCommandHandler(
			_importJobRepoMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns("admin@test.com");
	}

	private static ImportJob BuildRunningJob(int id = 1) => new()
	{
		Id = id,
		DataSourceId = 1,
		Status = (int)ImportJobStatus.Running
	};
}
