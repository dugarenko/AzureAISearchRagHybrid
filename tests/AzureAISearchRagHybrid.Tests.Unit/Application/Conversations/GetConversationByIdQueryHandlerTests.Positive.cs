using AzureAISearchRagHybrid.Application.Conversations.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class GetConversationByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_OwnerRequests_ShouldReturnSuccess()
	{
		SetupUser(userId: 1);
		_conversationsMock.Setup(r => r.GetWithMessagesAsync(1, default))
			.ReturnsAsync(BuildConversation(1, userId: 1));

		var result = await _handler.Handle(new GetConversationByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminRequestsOtherUserConversation_ShouldReturnSuccess()
	{
		SetupUser(userId: 99, isAdmin: true);
		_conversationsMock.Setup(r => r.GetWithMessagesAsync(1, default))
			.ReturnsAsync(BuildConversation(1, userId: 1));

		var result = await _handler.Handle(new GetConversationByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}
}
