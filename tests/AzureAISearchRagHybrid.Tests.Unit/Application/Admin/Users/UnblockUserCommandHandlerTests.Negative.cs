using AzureAISearchRagHybrid.Application.Admin.Users.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class UnblockUserCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole(RoleNames.Admin)).Returns(false);

		var result = await _handler.Handle(new UnblockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_usersMock.Setup(r => r.GetWithRolesAsync(99, default)).ReturnsAsync((User?)null);

		var result = await _handler.Handle(new UnblockUserCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedUser_ShouldReturnNotFound()
	{
		SetupAdminUser();
		var user = new User
		{
			Id = 2,
			Email = "x@x.com",
			FirstName = "A",
			LastName = "B",
			PasswordHash = "h",
			IsActive = false,
			IsDeleted = true,
			IsBlocked = true,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system",
			UserRoles = []
		};
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new UnblockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_UnblockAdminUser_ShouldReturnConflict()
	{
		SetupAdminUser();
		var adminUser = BuildAdminUser(id: 3);
		_usersMock.Setup(r => r.GetWithRolesAsync(3, default)).ReturnsAsync(adminUser);

		var result = await _handler.Handle(new UnblockUserCommand(3), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("User.IsAdmin");
	}

	[Fact]
	public async Task Handle_UserNotBlocked_ShouldReturnConflict()
	{
		SetupAdminUser();
		var user = new User
		{
			Id = 2,
			Email = "x@x.com",
			FirstName = "A",
			LastName = "B",
			PasswordHash = "h",
			IsActive = true,
			IsDeleted = false,
			IsBlocked = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system",
			UserRoles = []
		};
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new UnblockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("User.NotBlocked");
	}
}
