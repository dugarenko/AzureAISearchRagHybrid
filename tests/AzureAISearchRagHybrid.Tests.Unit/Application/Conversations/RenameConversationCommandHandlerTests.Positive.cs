using AzureAISearchRagHybrid.Application.Conversations.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class RenameConversationCommandHandlerTests
{
	[Fact]
	public async Task Handle_OwnerRenames_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.UpdateAsync(conversation, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new RenameConversationCommand(10, "New Title"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_OwnerRenames_ShouldUpdateTitle()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.UpdateAsync(conversation, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new RenameConversationCommand(10, "  New Title  "), default);

		conversation.Title.Should().Be("New Title");
	}

	[Fact]
	public async Task Handle_AdminRenamesOthersConversation_ShouldReturnSuccess()
	{
		SetupAdminUser(userId: 99);
		var conversation = BuildConversation(id: 10, userId: 5);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.UpdateAsync(conversation, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new RenameConversationCommand(10, "Admin Title"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_OwnerRenames_ShouldSetModifiedAt()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.UpdateAsync(conversation, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new RenameConversationCommand(10, "New"), default);

		conversation.ModifiedAt.Should().BeOnOrAfter(before);
	}

	[Fact]
	public async Task Handle_OwnerRenames_ShouldSetModifiedBy()
	{
		SetupAuthenticatedUser(userId: 1);
		_currentUserMock.Setup(u => u.Email).Returns("owner@test.com");
		var conversation = BuildConversation(id: 10, userId: 1);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);
		_conversationsMock.Setup(r => r.UpdateAsync(conversation, default)).Returns(Task.CompletedTask);
		_conversationsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new RenameConversationCommand(10, "New"), default);

		conversation.ModifiedBy.Should().Be("owner@test.com");
	}
}
