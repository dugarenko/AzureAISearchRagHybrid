using AzureAISearchRagHybrid.Application.Admin.Users.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class BlockUserCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole(RoleNames.Admin)).Returns(false);

		var result = await _handler.Handle(new BlockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole(RoleNames.Admin)).Returns(false);

		var result = await _handler.Handle(new BlockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_usersMock.Setup(r => r.GetWithRolesAsync(99, default)).ReturnsAsync((User?)null);

		var result = await _handler.Handle(new BlockUserCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedUser_ShouldReturnNotFound()
	{
		SetupAdminUser();
		var user = BuildRegularUser(id: 2, isDeleted: true);
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new BlockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_BlockAdminUser_ShouldReturnConflict()
	{
		SetupAdminUser();
		var adminUser = BuildAdminUser(id: 3);
		_usersMock.Setup(r => r.GetWithRolesAsync(3, default)).ReturnsAsync(adminUser);

		var result = await _handler.Handle(new BlockUserCommand(3), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("User.IsAdmin");
	}

	[Fact]
	public async Task Handle_AlreadyBlockedUser_ShouldReturnConflict()
	{
		SetupAdminUser();
		var user = BuildRegularUser(id: 2, isBlocked: true);
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);

		var result = await _handler.Handle(new BlockUserCommand(2), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("User.AlreadyBlocked");
	}
}
