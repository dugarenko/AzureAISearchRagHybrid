using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandHandlerTests
{
	private readonly Mock<IApplicationSettingRepository> _settingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdateApplicationSettingCommandHandler _handler;

	public UpdateApplicationSettingCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_handler = new UpdateApplicationSettingCommandHandler(
			_settingsMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static ApplicationSetting BuildSetting(
		int id,
		string key = "SiteTitle",
		string value = "Old",
		ApplicationSettingValueType valueType = ApplicationSettingValueType.String,
		string? description = null) => new()
		{
			Id = id,
			Key = key,
			Value = value,
			ValueType = valueType.ToString(),
			Description = description
		};

	private void SetupSave(ApplicationSetting setting)
	{
		_settingsMock.Setup(r => r.UpdateAsync(It.IsAny<ApplicationSetting>(), default)).Returns(Task.CompletedTask);
		_settingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
	}
}
