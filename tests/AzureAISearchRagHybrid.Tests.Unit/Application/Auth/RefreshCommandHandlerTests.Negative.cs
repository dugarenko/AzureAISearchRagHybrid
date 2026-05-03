using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RefreshCommandHandlerTests
{
	[Fact]
	public async Task Handle_RotationDisabled_ShouldReturnUnauthorized()
	{
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync((ApplicationSetting?)null);

		var result = await _handler.Handle(new RefreshCommand("any-token"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.TokenRotationDisabled");
	}

	[Fact]
	public async Task Handle_TokenNotFound_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync("unknown", It.IsAny<CancellationToken>()))
			.ReturnsAsync((RefreshToken?)null);

		var result = await _handler.Handle(new RefreshCommand("unknown"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.RefreshTokenInvalid");
	}

	[Fact]
	public async Task Handle_TokenExpired_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		token.ExpiresAt = DateTime.UtcNow.AddSeconds(-1);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Code.Should().Be("Auth.RefreshTokenInvalid");
	}

	[Fact]
	public async Task Handle_TokenJustExpired_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		var token = BuildValidToken(user);
		token.ExpiresAt = DateTime.UtcNow.AddMilliseconds(-1);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Code.Should().Be("Auth.RefreshTokenInvalid");
	}

	[Fact]
	public async Task Handle_RevokedToken_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		var token = BuildValidToken(user, isRevoked: true);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_refreshTokensMock
			.Setup(r => r.RevokeAllByFamilyAsync(token.FamilyId, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.AddAsync(It.IsAny<SecurityIncident>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Code.Should().Be("Auth.RefreshTokenRevoked");
	}

	[Fact]
	public async Task Handle_RevokedToken_ShouldRevokeFamilyTokens()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		var token = BuildValidToken(user, isRevoked: true);
		var familyId = token.FamilyId;
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_refreshTokensMock
			.Setup(r => r.RevokeAllByFamilyAsync(familyId, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.AddAsync(It.IsAny<SecurityIncident>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);

		await _handler.Handle(new RefreshCommand(token.Token), default);

		_refreshTokensMock.Verify(
			r => r.RevokeAllByFamilyAsync(familyId, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_RevokedToken_ShouldCreateSecurityIncident()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		var token = BuildValidToken(user, isRevoked: true);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);
		_refreshTokensMock
			.Setup(r => r.RevokeAllByFamilyAsync(token.FamilyId, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.AddAsync(It.IsAny<SecurityIncident>(), It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);
		_incidentsMock
			.Setup(i => i.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);

		await _handler.Handle(new RefreshCommand(token.Token), default);

		_incidentsMock.Verify(
			i => i.AddAsync(
				It.Is<SecurityIncident>(inc =>
					inc.Type == (int)SecurityIncidentType.TokenTheft &&
					inc.Status == (int)SecurityIncidentStatus.Active &&
					inc.UserId == user.Id),
				It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_BlockedUser_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		user.IsBlocked = true;
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.InvalidCredentials");
	}

	[Fact]
	public async Task Handle_InactiveUser_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		user.IsActive = false;
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.InvalidCredentials");
	}

	[Fact]
	public async Task Handle_DeletedUser_ShouldReturnUnauthorized()
	{
		SetupRotationEnabled();
		var user = BuildActiveUser();
		user.IsDeleted = true;
		var token = BuildValidToken(user);
		_refreshTokensMock
			.Setup(r => r.GetByTokenAsync(token.Token, It.IsAny<CancellationToken>()))
			.ReturnsAsync(token);

		var result = await _handler.Handle(new RefreshCommand(token.Token), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
		result.Error.Code.Should().Be("Auth.InvalidCredentials");
	}
}
