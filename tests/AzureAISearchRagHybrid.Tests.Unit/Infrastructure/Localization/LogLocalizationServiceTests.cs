using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Infrastructure.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Localization;

public partial class LogLocalizationServiceTests
{
	private readonly Mock<IApplicationSettingRepository> _settingsMock = new();

	private LogLocalizationService CreateSut()
	{
		return new LogLocalizationService(_settingsMock.Object);
	}

	private void SetupSetting(string? value)
	{
		var setting = value is null
			? null
			: new ApplicationSetting { Key = "LogLanguage", Value = value };

		_settingsMock
			.Setup(r => r.GetByKeyAsync("LogLanguage", It.IsAny<CancellationToken>()))
			.ReturnsAsync(setting);
	}
}