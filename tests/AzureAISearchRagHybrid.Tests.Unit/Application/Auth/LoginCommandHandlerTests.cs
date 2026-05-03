using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class LoginCommandHandlerTests
{
	private readonly Mock<IUserRepository> _userRepoMock = new();
	private readonly Mock<ITokenService> _tokenServiceMock = new();
	private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
	private readonly Mock<IRefreshTokenRepository> _refreshTokensMock = new();
	private readonly Mock<IApplicationSettingRepository> _settingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly LoginCommandHandler _handler;

	public LoginCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_settingsMock
			.Setup(s => s.GetByKeyAsync("Security:TokenRotation:Enabled", It.IsAny<CancellationToken>()))
			.ReturnsAsync((ApplicationSetting?)null);

		_handler = new LoginCommandHandler(
			_userRepoMock.Object,
			_tokenServiceMock.Object,
			_passwordHasherMock.Object,
			_refreshTokensMock.Object,
			_settingsMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private static User BuildActiveUser(int id = 1, string email = "user@example.com", string hash = "hash") => new()
	{
		Id = id,
		Email = email,
		PasswordHash = hash,
		FirstName = "Jan",
		LastName = "Kowalski",
		IsActive = true,
		IsDeleted = false
	};

	private static TokenResult BuildToken()
	{
		return new TokenResult
		{
			Token = "jwt.token.here",
			ExpiresIn = 3600,
			ExpiresAt = DateTime.UtcNow.AddHours(1)
		};
	}
}
