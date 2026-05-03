using AzureAISearchRagHybrid.Application.UserSettings.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class UpdateUserSettingsCommandHandlerTests
{
	private readonly Mock<IUserRepository> _usersMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UpdateUserSettingsCommandHandler _handler;

	public UpdateUserSettingsCommandHandlerTests()
	{
		_handler = new UpdateUserSettingsCommandHandler(
			_usersMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1, string email = "user@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static User BuildUser(int id = 1, UserSetting? settings = null)
	{
		return new User
		{
			Id = id,
			Email = "user@test.com",
			FirstName = "Jan",
			LastName = "Kowalski",
			PasswordHash = "hash",
			IsActive = true,
			IsDeleted = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system",
			UserSetting = settings
		};
	}

	private static UpdateUserSettingsCommand BuildCommand()
	{
		return new UpdateUserSettingsCommand
		{
			DefaultConversationTitle = null,
			MaxMessagesInView = 50
		};
	}
}
