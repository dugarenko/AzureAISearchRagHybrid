using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class LoginCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidCredentials_ShouldReturnSuccess()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync("user@example.com", default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify("pass", "hash")).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(1, default)).ReturnsAsync(["User"]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand("user@example.com", "pass"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCredentials_ShouldReturnAccessToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync(["User"]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.Value.AccessToken.Should().Be("jwt.token.here");
	}

	[Fact]
	public async Task Handle_ValidCredentials_ShouldReturnCorrectEmail()
	{
		var user = BuildActiveUser(email: "jan@test.pl");
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.Value.Email.Should().Be("jan@test.pl");
	}

	[Fact]
	public async Task Handle_ValidCredentials_ShouldCallTokenServiceOnce()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		_tokenServiceMock.Verify(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCredentials_ShouldIncludeRolesInResponse()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync(["Admin", "User"]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.Value.Roles.Should().BeEquivalentTo(new[] { "Admin", "User" });
	}

	[Fact]
	public async Task Handle_ValidCredentials_NoRoles_ShouldReturnEmptyRolesList()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.Value.Roles.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_RotationEnabled_ShouldReturnRefreshToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync(["User"]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("refresh-token-value");
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "true" });
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", It.IsAny<CancellationToken>()))
			.ReturnsAsync((ApplicationSetting?)null);
		_refreshTokensMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.RefreshToken.Should().Be("refresh-token-value");
	}

	[Fact]
	public async Task Handle_RotationEnabled_ShouldPersistRefreshToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("my-refresh-token");
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "true" });
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:RefreshTokenExpiryDays", Value = "7" });
		_refreshTokensMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		_refreshTokensMock.Verify(
			r => r.AddAsync(It.Is<RefreshToken>(t => t.Token == "my-refresh-token" && t.UserId == user.Id),
				It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_RotationDisabled_ShouldReturnEmptyRefreshToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.RefreshToken.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_RotationEnabled_ExpiryDaysZeroInSetting_ShouldUseFallback30Days()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("tok");
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "true" });
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:RefreshTokenExpiryDays", Value = "0" });
		RefreshToken? captured = null;
		_refreshTokensMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()))
			.Callback<RefreshToken, CancellationToken>((t, _) => captured = t)
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		captured!.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(30), TimeSpan.FromSeconds(5));
	}

	[Fact]
	public async Task Handle_RotationEnabled_ExpiryDaysOne_ShouldExpireInOneDay()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("tok");
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "true" });
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:RefreshTokenExpiryDays", Value = "1" });
		RefreshToken? captured = null;
		_refreshTokensMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()))
			.Callback<RefreshToken, CancellationToken>((t, _) => captured = t)
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		captured!.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(1), TimeSpan.FromSeconds(5));
	}
}
