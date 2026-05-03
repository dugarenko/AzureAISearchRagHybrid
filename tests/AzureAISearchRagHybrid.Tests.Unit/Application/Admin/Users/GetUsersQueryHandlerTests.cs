using AzureAISearchRagHybrid.Application.Admin.Users.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class GetUsersQueryHandlerTests
{
	private readonly Mock<IUserRepository> _usersMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetUsersQueryHandler _handler;

	public GetUsersQueryHandlerTests()
	{
		_handler = new GetUsersQueryHandler(_usersMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static User BuildUser(int id, string email, bool isActive = true) => new()
	{
		Id = id,
		Email = email,
		FirstName = "Jan",
		LastName = "Kowalski",
		IsActive = isActive,
		IsBlocked = false,
		CreatedAt = DateTime.UtcNow,
		PasswordHash = "hash",
		CreatedBy = "system"
	};

	private static PagedResult<User> BuildPaged(params User[] users) =>
		new(users, users.Length, 1, 20);
}
