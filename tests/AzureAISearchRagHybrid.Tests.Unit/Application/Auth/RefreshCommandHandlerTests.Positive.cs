using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RefreshCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidToken_ShouldReturnSuccess()
	{
		SetupRotationEnabled();
		SetupRefreshTokenExpiryDays(7);
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_usersMock
			.Setup(r => r.GetRoleNamesAsync(user.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(["User"]);
		_tokenServiceMock
			.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(BuildAccessToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("new-refresh-token");
		_refreshTokensMock
			.Setup(r => r.RevokeAsync(token.Token, "new-refresh-token", It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock
			.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldReturnNewAccessToken()
	{
		SetupRotationEnabled();
		SetupRefreshTokenExpiryDays();
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_usersMock
			.Setup(r => r.GetRoleNamesAsync(user.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync([]);
		_tokenServiceMock
			.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(BuildAccessToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("new-refresh-token");
		_refreshTokensMock
			.Setup(r => r.RevokeAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.Value.AccessToken.Should().Be("new-access-token");
		result.Value.RefreshToken.Should().Be("new-refresh-token");
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldRevokeOldToken()
	{
		SetupRotationEnabled();
		SetupRefreshTokenExpiryDays();
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_usersMock
			.Setup(r => r.GetRoleNamesAsync(user.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync([]);
		_tokenServiceMock
			.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(BuildAccessToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("new-refresh-token");
		_refreshTokensMock
			.Setup(r => r.RevokeAsync(token.Token, "new-refresh-token", It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		await _handler.Handle(new RefreshCommand(token.Token), default);

		_refreshTokensMock.Verify(
			r => r.RevokeAsync(token.Token, "new-refresh-token", It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldSaveNewTokenInSameFamily()
	{
		SetupRotationEnabled();
		SetupRefreshTokenExpiryDays();
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		var familyId = token.FamilyId;
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_usersMock
			.Setup(r => r.GetRoleNamesAsync(user.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync([]);
		_tokenServiceMock
			.Setup(t => t.GenerateTokenAsync(user, It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(BuildAccessToken()));
		_tokenServiceMock.Setup(t => t.GenerateRefreshToken()).Returns("new-refresh-token");
		_refreshTokensMock
			.Setup(r => r.RevokeAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.RefreshToken>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_refreshTokensMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

		await _handler.Handle(new RefreshCommand(token.Token), default);

		_refreshTokensMock.Verify(
			r => r.AddAsync(
				It.Is<Core.Entities.RefreshToken>(t => t.FamilyId == familyId && t.Token == "new-refresh-token"),
				It.IsAny<CancellationToken>()),
			Times.Once);
	}
}
