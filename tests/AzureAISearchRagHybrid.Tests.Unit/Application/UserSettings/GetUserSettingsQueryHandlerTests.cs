using AzureAISearchRagHybrid.Application.UserSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class GetUserSettingsQueryHandlerTests
{
	private readonly Mock<IUserRepository> _usersMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetUserSettingsQueryHandler _handler;

	public GetUserSettingsQueryHandlerTests()
	{
		_handler = new GetUserSettingsQueryHandler(_usersMock.Object, _currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1, string? email = "user@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static User BuildUser(int id, UserSetting? setting = null)
	{
		return new User
		{
			Id = id,
			Email = "user@test.com",
			FirstName = "Jan",
			LastName = "K",
			IsActive = true,
			IsBlocked = false,
			PasswordHash = "hash",
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system",
			UserSetting = setting
		};
	}

	private static UserSetting BuildSetting(int userId)
	{
		return new UserSetting
		{
			UserId = userId,
			MaxMessagesInView = 50,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system"
		};
	}
}
