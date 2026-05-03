using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class DeleteConversationCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(new DeleteConversationCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NotOwnerNotAdmin_ShouldReturnForbidden()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 5);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);

		var result = await _handler.Handle(new DeleteConversationCommand(10), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_ConversationNotFound_ShouldReturnNotFound()
	{
		SetupAuthenticatedUser();
		_conversationsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((Conversation?)null);

		var result = await _handler.Handle(new DeleteConversationCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_AlreadyDeletedConversation_ShouldReturnNotFound()
	{
		SetupAuthenticatedUser(userId: 1);
		var conversation = BuildConversation(id: 10, userId: 1, isDeleted: true);
		_conversationsMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(conversation);

		var result = await _handler.Handle(new DeleteConversationCommand(10), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
