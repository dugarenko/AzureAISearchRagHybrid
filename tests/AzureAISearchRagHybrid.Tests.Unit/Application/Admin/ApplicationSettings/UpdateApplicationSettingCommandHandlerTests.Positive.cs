using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class UpdateApplicationSettingCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var setting = BuildSetting(1);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "New Value" }, default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldTrimValue()
	{
		SetupAdminUser();
		var setting = BuildSetting(1);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "  Trimmed Value  " }, default);

		result.Value.Value.Should().Be("Trimmed Value");
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldCallUpdateAndSave()
	{
		SetupAdminUser();
		var setting = BuildSetting(1);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "X" }, default);

		_settingsMock.Verify(r => r.UpdateAsync(It.IsAny<ApplicationSetting>(), default), Times.Once);
		_settingsMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldSetModifiedFields()
	{
		SetupAdminUser("editor@test.com");
		var setting = BuildSetting(1);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var before = DateTime.UtcNow;
		await _handler.Handle(new UpdateApplicationSettingCommand { Id = 1, Value = "X" }, default);

		setting.ModifiedAt.Should().NotBeNull();
		setting.ModifiedAt.Should().BeOnOrAfter(before);
		setting.ModifiedBy.Should().Be("editor@test.com");
	}

	[Theory]
	[InlineData("true")]
	[InlineData("false")]
	[InlineData("True")]
	[InlineData("False")]
	public async Task Handle_BooleanSetting_ValidValue_ShouldReturnSuccess(string validValue)
	{
		SetupAdminUser();
		var setting = BuildSetting(1, valueType: ApplicationSettingValueType.Boolean);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = validValue }, default);

		result.IsSuccess.Should().BeTrue();
	}

	[Theory]
	[InlineData("1")]
	[InlineData("60")]
	[InlineData("30")]
	[InlineData("999")]
	public async Task Handle_IntegerSetting_PositiveValue_ShouldReturnSuccess(string validValue)
	{
		SetupAdminUser();
		var setting = BuildSetting(1, valueType: ApplicationSettingValueType.Integer);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = validValue }, default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnCorrectValueType()
	{
		SetupAdminUser();
		var setting = BuildSetting(1, valueType: ApplicationSettingValueType.Integer);
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = "60" }, default);

		result.Value.ValueType.Should().Be("Integer");
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnAllDtoFields()
	{
		SetupAdminUser("editor@test.com");
		var setting = BuildSetting(1, key: "MyKey", value: "OldVal",
			valueType: ApplicationSettingValueType.Boolean, description: "Test desc");
		_settingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);
		SetupSave(setting);

		var result = await _handler.Handle(
			new UpdateApplicationSettingCommand { Id = 1, Value = "true" }, default);

		result.Value.Id.Should().Be(1);
		result.Value.Key.Should().Be("MyKey");
		result.Value.Value.Should().Be("true");
		result.Value.ValueType.Should().Be("Boolean");
		result.Value.Description.Should().Be("Test desc");
		result.Value.ModifiedBy.Should().Be("editor@test.com");
		result.Value.ModifiedAt.Should().NotBeNull();
	}
}
