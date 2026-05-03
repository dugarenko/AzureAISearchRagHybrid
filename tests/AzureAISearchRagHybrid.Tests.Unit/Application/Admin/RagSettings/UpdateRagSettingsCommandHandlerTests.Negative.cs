using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class UpdateRagSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_SettingsNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((RagSetting?)null);

		var result = await _handler.Handle(BuildCommand(id: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NameChangedToExistingName_ShouldReturnConflict()
	{
		SetupAdminUser();
		var setting = BuildRagSetting(name: "Old Name");
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		_ragSettingsMock.Setup(r => r.NameExistsAsync("Taken Name", default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(name: "Taken Name"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
