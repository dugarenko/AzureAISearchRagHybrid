using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class UpdateRagSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminUpdatesRagSettings_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_SameName_ShouldSkipDuplicateCheck()
	{
		SetupAdminUser();
		var setting = BuildRagSetting(name: "Same Name");
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(name: "Same Name"), default);

		_ragSettingsMock.Verify(r => r.NameExistsAsync(It.IsAny<string>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_ChangedName_ShouldTrimAndSave()
	{
		SetupAdminUser();
		var setting = BuildRagSetting(name: "Old Name");
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(name: "  New Name  "), default);

		setting.Name.Should().Be("New Name");
	}

	[Fact]
	public async Task Handle_IsDefaultTrue_ShouldCallSetDefault()
	{
		SetupAdminUser();
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.SetDefaultAsync(1, default)).Returns(Task.CompletedTask);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(isDefault: true), default);

		_ragSettingsMock.Verify(r => r.SetDefaultAsync(1, default), Times.Once);
	}

	[Fact]
	public async Task Handle_IsDefaultFalse_ShouldNotCallSetDefault()
	{
		SetupAdminUser();
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(isDefault: false), default);

		_ragSettingsMock.Verify(r => r.SetDefaultAsync(It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_Update_ShouldSetModifiedByFromEmail()
	{
		SetupAdminUser("editor@test.com");
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		setting.ModifiedBy.Should().Be("editor@test.com");
	}
}
