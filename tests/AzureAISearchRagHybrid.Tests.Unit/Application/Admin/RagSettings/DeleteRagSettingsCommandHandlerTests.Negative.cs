using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class DeleteRagSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new DeleteRagSettingsCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_SettingsNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((RagSetting?)null);

		var result = await _handler.Handle(new DeleteRagSettingsCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DefaultSettings_ShouldReturnValidationError()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildRagSetting(isDefault: true));

		var result = await _handler.Handle(new DeleteRagSettingsCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_DefaultSettings_ShouldNotCallDelete()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildRagSetting(isDefault: true));

		await _handler.Handle(new DeleteRagSettingsCommand(1), default);

		_ragSettingsMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), default), Times.Never);
	}
}
