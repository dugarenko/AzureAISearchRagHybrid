using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class LoginCommandHandlerTests
{
	[Fact]
	public async Task Handle_UserNotFound_ShouldReturnUnauthorized()
	{
		_userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), default)).ReturnsAsync((User?)null);

		var result = await _handler.Handle(new LoginCommand("notexist@test.com", "pass"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserIsDeleted_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		user.IsDeleted = true;
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserIsInactive_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		user.IsActive = false;
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_WrongPassword_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(false);

		var result = await _handler.Handle(new LoginCommand(user.Email, "wrong"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_WrongPassword_ShouldNotCallTokenService()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(false);

		await _handler.Handle(new LoginCommand(user.Email, "wrong"), default);

		_tokenServiceMock.Verify(t => t.GenerateTokenAsync(It.IsAny<User>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_TokenServiceFails_ShouldReturnFailure()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Failure<TokenResult>(Error.ExternalServiceError("JWT", "signing error")));

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsFailure.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_BlockedUser_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		user.IsBlocked = true;
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.AccountBlocked");
	}

	[Fact]
	public async Task Handle_BlockedUser_ShouldNotCallPasswordHasher()
	{
		var user = BuildActiveUser();
		user.IsBlocked = true;
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		_passwordHasherMock.Verify(h => h.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
	}

	[Fact]
	public async Task Handle_RotationDisabled_ShouldNotCallRefreshTokenRepository()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));

		await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		_refreshTokensMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_RotationSettingFalseString_ShouldNotCreateRefreshToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "false" });

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.RefreshToken.Should().BeEmpty();
		_refreshTokensMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_RotationSettingInvalidString_ShouldNotCreateRefreshToken()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), user.PasswordHash)).Returns(true);
		_userRepoMock.Setup(r => r.GetRoleNamesAsync(user.Id, default)).ReturnsAsync([]);
		_tokenServiceMock.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), default))
			.ReturnsAsync(Result.Success(BuildToken()));
		_settingsMock.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting { Key = "Security:TokenRotation:Enabled", Value = "notabool" });

		var result = await _handler.Handle(new LoginCommand(user.Email, "pass"), default);

		result.IsSuccess.Should().BeTrue();
		_refreshTokensMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
