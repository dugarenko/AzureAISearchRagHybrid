using AzureAISearchRagHybrid.Application.Admin.Users.Commands;
using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class UnblockUserCommandHandlerTests
{
	private readonly Mock<IUserRepository> _usersMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UnblockUserCommandHandler _handler;

	public UnblockUserCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_handler = new UnblockUserCommandHandler(
			_usersMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole(RoleNames.Admin)).Returns(true);
	}

	private static User BuildBlockedUser(int id = 2) => new()
	{
		Id = id,
		Email = "user@test.com",
		FirstName = "Jan",
		LastName = "Kowalski",
		PasswordHash = "hash",
		IsActive = true,
		IsBlocked = true,
		IsDeleted = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system",
		UserRoles = []
	};

	private static User BuildAdminUser(int id = 99) => new()
	{
		Id = id,
		Email = "admin@test.com",
		FirstName = "Admin",
		LastName = "User",
		PasswordHash = "hash",
		IsActive = true,
		IsDeleted = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system",
		UserRoles =
		[
			new UserRole
			{
				RoleId = 1, UserId = id, CreatedAt = DateTime.UtcNow, CreatedBy = "system",
				Role = new Role { Id = 1, Name = RoleNames.Admin, CreatedAt = DateTime.UtcNow, CreatedBy = "system" }
			}
		]
	};
}
