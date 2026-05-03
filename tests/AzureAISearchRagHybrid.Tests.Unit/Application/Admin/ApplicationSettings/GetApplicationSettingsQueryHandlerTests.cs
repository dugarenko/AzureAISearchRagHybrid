using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class GetApplicationSettingsQueryHandlerTests
{
	private readonly Mock<IApplicationSettingRepository> _settingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetApplicationSettingsQueryHandler _handler;

	public GetApplicationSettingsQueryHandlerTests()
	{
		_handler = new GetApplicationSettingsQueryHandler(_settingsMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static ApplicationSetting BuildSetting(int id, string key, string value,
		string valueType = "String", string? description = null) => new()
		{
			Id = id,
			Key = key,
			Value = value,
			ValueType = valueType,
			Description = description
		};
}
