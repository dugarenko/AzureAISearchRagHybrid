using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RefreshCommandHandlerTests
{
	private readonly Mock<IRefreshTokenRepository> _refreshTokensMock = new();
	private readonly Mock<ISecurityIncidentRepository> _incidentsMock = new();
	private readonly Mock<IApplicationSettingRepository> _settingsMock = new();
	private readonly Mock<IUserRepository> _usersMock = new();
	private readonly Mock<ITokenService> _tokenServiceMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly RefreshCommandHandler _handler;

	public RefreshCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_currentUserMock.Setup(c => c.IpAddress).Returns("127.0.0.1");

		_handler = new RefreshCommandHandler(
			_refreshTokensMock.Object,
			_incidentsMock.Object,
			_settingsMock.Object,
			_usersMock.Object,
			_tokenServiceMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupRotationEnabled(bool enabled = true)
	{
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting
			{
				Key = "Security:TokenRotation:Enabled",
				Value = enabled.ToString().ToLower()
			});
	}

	private void SetupRefreshTokenExpiryDays(int days = 30)
	{
		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", It.IsAny<CancellationToken>()))
			.ReturnsAsync(new ApplicationSetting
			{
				Key = "Security:TokenRotation:RefreshTokenExpiryDays",
				Value = days.ToString()
			});
	}

	private static User BuildActiveUser(int id = 1, string email = "user@example.com") => new()
	{
		Id = id,
		Email = email,
		FirstName = "Jan",
		LastName = "Kowalski",
		PasswordHash = "hash",
		IsActive = true,
		IsDeleted = false,
		IsBlocked = false
	};

	private static RefreshToken BuildValidToken(User user, bool isRevoked = false) => new()
	{
		Id = 1,
		Token = "valid-refresh-token",
		FamilyId = Guid.NewGuid(),
		UserId = user.Id,
		User = user,
		ExpiresAt = DateTime.UtcNow.AddDays(7),
		IpAddress = "10.0.0.1",
		IsRevoked = isRevoked
	};

	private static TokenResult BuildAccessToken()
	{
		return new TokenResult
		{
			Token = "new-access-token",
			ExpiresIn = 3600,
			ExpiresAt = DateTime.UtcNow.AddHours(1)
		};
	}
}
