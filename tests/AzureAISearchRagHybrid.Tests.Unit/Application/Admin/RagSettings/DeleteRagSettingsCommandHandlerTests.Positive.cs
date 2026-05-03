using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class DeleteRagSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminDeletesNonDefaultSettings_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildRagSetting(isDefault: false));
		_ragSettingsMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteRagSettingsCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletesSettings_ShouldCallDeleteAndSave()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildRagSetting(isDefault: false));
		_ragSettingsMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteRagSettingsCommand(1), default);

		_ragSettingsMock.Verify(r => r.DeleteAsync(1, default), Times.Once);
		_ragSettingsMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
