using AzureAISearchRagHybrid.Application.UserSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class GetUserSettingsQueryHandlerTests
{
	[Fact]
	public async Task Handle_UserWithExistingSettings_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser();
		_usersMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default))
			.ReturnsAsync(BuildUser(1, BuildSetting(1)));

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UserWithExistingSettings_ShouldReturnMappedDto()
	{
		SetupAuthenticatedUser();
		_usersMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default))
			.ReturnsAsync(BuildUser(1, BuildSetting(1)));

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.Value.MaxMessagesInView.Should().Be(50);
	}

	[Fact]
	public async Task Handle_UserWithoutSettings_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser();
		_usersMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default))
			.ReturnsAsync(BuildUser(1, setting: null));
		_usersMock.Setup(r => r.UpdateAsync(It.IsAny<User>(), default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UserWithoutSettings_ShouldCreateDefaultSettings()
	{
		SetupAuthenticatedUser();
		_usersMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default))
			.ReturnsAsync(BuildUser(1, setting: null));
		_usersMock.Setup(r => r.UpdateAsync(It.IsAny<User>(), default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.Value.MaxMessagesInView.Should().Be(50);
		_usersMock.Verify(r => r.UpdateAsync(It.IsAny<User>(), default), Times.Once);
		_usersMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
