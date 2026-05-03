using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "X" }, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_SettingNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((ApplicationSetting?)null);

		var result = await _handler.Handle(new UpdateApplicationSettingCommand { Id = 99, Value = "X" }, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Theory]
	[InlineData("banana")]
	[InlineData("yes")]
	[InlineData("1")]
	[InlineData("")]
	public async Task Handle_BooleanSetting_InvalidValue_ShouldReturnValidationError(string invalidValue)
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetByIdAsync(1, default))
			.ReturnsAsync(BuildSetting(1, valueType: ApplicationSettingValueType.Boolean));

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = invalidValue }, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
		result.Error.Code.Should().Be("ApplicationSetting.InvalidBooleanValue");
	}

	[Fact]
	public async Task Handle_BooleanSetting_InvalidValue_ShouldNotCallSave()
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetByIdAsync(1, default))
			.ReturnsAsync(BuildSetting(1, valueType: ApplicationSettingValueType.Boolean));

		await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "banana" }, default);

		_settingsMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
	}

	[Theory]
	[InlineData("banana")]
	[InlineData("abc")]
	[InlineData("3.14")]
	[InlineData("")]
	public async Task Handle_IntegerSetting_NonNumericValue_ShouldReturnValidationError(string invalidValue)
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetByIdAsync(1, default))
			.ReturnsAsync(BuildSetting(1, valueType: ApplicationSettingValueType.Integer));

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = invalidValue }, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
		result.Error.Code.Should().Be("ApplicationSetting.InvalidIntegerValue");
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-1")]
	[InlineData("-100")]
	public async Task Handle_IntegerSetting_NonPositiveValue_ShouldReturnValidationError(string invalidValue)
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetByIdAsync(1, default))
			.ReturnsAsync(BuildSetting(1, valueType: ApplicationSettingValueType.Integer));

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = invalidValue }, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Code.Should().Be("ApplicationSetting.InvalidIntegerValue");
	}
}
