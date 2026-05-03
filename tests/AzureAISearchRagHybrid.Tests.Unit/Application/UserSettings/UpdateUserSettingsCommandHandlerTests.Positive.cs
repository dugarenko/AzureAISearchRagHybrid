using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class UpdateUserSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_UserWithExistingSettings_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser();
		var existing = new UserSetting
		{
			Id = 1,
			UserId = 1,
			MaxMessagesInView = 20,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system"
		};
		var user = BuildUser(id: 1, settings: existing);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UserWithExistingSettings_ShouldUpdateValues()
	{
		SetupAuthenticatedUser();
		var existing = new UserSetting
		{
			Id = 1,
			UserId = 1,
			MaxMessagesInView = 20,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system"
		};
		var user = BuildUser(id: 1, settings: existing);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		user.UserSetting!.MaxMessagesInView.Should().Be(50);
	}

	[Fact]
	public async Task Handle_UserWithExistingSettings_ShouldSetModifiedAt()
	{
		SetupAuthenticatedUser();
		var existing = new UserSetting
		{
			Id = 1,
			UserId = 1,
			MaxMessagesInView = 20,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system"
		};
		var user = BuildUser(id: 1, settings: existing);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);

		user.UserSetting!.ModifiedAt.Should().BeOnOrAfter(before);
	}

	[Fact]
	public async Task Handle_UserWithoutSettings_ShouldCreateNewSettings()
	{
		SetupAuthenticatedUser();
		var user = BuildUser(id: 1, settings: null);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
		user.UserSetting.Should().NotBeNull();
	}

	[Fact]
	public async Task Handle_UserWithoutSettings_CreatedByFromEmail()
	{
		SetupAuthenticatedUser(email: "jan@test.pl");
		var user = BuildUser(id: 1, settings: null);
		_usersMock.Setup(r => r.GetWithSettingsAsync(1, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		user.UserSetting!.CreatedBy.Should().Be("jan@test.pl");
	}
}
