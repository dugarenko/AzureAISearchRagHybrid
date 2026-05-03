using AzureAISearchRagHybrid.Application.Conversations.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class DeleteConversationCommandHandlerTests
{
	[Fact]
	public async Task Handle_OwnerDeletes_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.DeleteAsync(10, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteConversationCommand(10), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletesOthersConversation_ShouldReturnSuccess()
	{
		SetupAdminUser(userId: 99);
		var conversation = BuildConversation(id: 10, userId: 5);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.DeleteAsync(10, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteConversationCommand(10), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_OwnerDeletes_ShouldCallDeleteAsync()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.DeleteAsync(10, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteConversationCommand(10), default);

		_conversationsMock.Verify(r => r.DeleteAsync(10, default), Times.Once);
	}
}
