using AzureAISearchRagHybrid.Application.Admin.Users.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class BlockUserCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminBlocksRegularUser_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var user = BuildRegularUser(id: 2);
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.SetBlockedAsync(2, true, It.IsAny<string>(), It.IsAny<DateTime>(), default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new BlockUserCommand(2), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminBlocksRegularUser_ShouldCallSetBlocked()
	{
		SetupAdminUser();
		var user = BuildRegularUser(id: 2);
		_usersMock.Setup(r => r.GetWithRolesAsync(2, default)).ReturnsAsync(user);
		_usersMock.Setup(r => r.SetBlockedAsync(2, true, It.IsAny<string>(), It.IsAny<DateTime>(), default)).Returns(Task.CompletedTask);
		_usersMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new BlockUserCommand(2), default);

		_usersMock.Verify(r => r.SetBlockedAsync(2, true, It.IsAny<string>(), It.IsAny<DateTime>(), default), Times.Once);
	}
}
