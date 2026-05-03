using AzureAISearchRagHybrid.Application.Conversations.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class GetConversationByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(new GetConversationByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_ConversationNotFound_ShouldReturnNotFound()
	{
		SetupUser(userId: 1);
		_conversationsMock.Setup(r => r.GetWithMessagesAsync(99, default))
			.ReturnsAsync((Conversation?)null);

		var result = await _handler.Handle(new GetConversationByIdQuery(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedConversation_ShouldReturnNotFound()
	{
		SetupUser(userId: 1);
		_conversationsMock.Setup(r => r.GetWithMessagesAsync(1, default))
			.ReturnsAsync(BuildConversation(1, userId: 1, isDeleted: true));

		var result = await _handler.Handle(new GetConversationByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NonOwnerNonAdmin_ShouldReturnForbidden()
	{
		SetupUser(userId: 2, isAdmin: false);
		_conversationsMock.Setup(r => r.GetWithMessagesAsync(1, default))
			.ReturnsAsync(BuildConversation(1, userId: 1));

		var result = await _handler.Handle(new GetConversationByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}
}
