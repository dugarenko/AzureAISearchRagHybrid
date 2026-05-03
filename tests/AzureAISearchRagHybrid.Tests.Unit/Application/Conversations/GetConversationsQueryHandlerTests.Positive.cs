using AzureAISearchRagHybrid.Application.Conversations.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class GetConversationsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser(1);
		_conversationsMock.Setup(r => r.GetByUserIdAsync(1, 1, 20, default))
			.ReturnsAsync(PagedResult<Conversation>.Empty());

		var result = await _handler.Handle(new GetConversationsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ConversationsExist_ShouldReturnPagedDtos()
	{
		SetupAuthenticatedUser(1);
		var paged = new PagedResult<Conversation>(
			new[] { BuildConversation(1), BuildConversation(2) }, 2, 1, 20);
		_conversationsMock.Setup(r => r.GetByUserIdAsync(1, 1, 20, default)).ReturnsAsync(paged);

		var result = await _handler.Handle(new GetConversationsQuery(), default);

		result.Value.Items.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldPassUserIdToRepository()
	{
		SetupAuthenticatedUser(42);
		_conversationsMock.Setup(r => r.GetByUserIdAsync(42, 1, 20, default))
			.ReturnsAsync(PagedResult<Conversation>.Empty());

		var result = await _handler.Handle(new GetConversationsQuery(), default);

		result.IsSuccess.Should().BeTrue();
		_conversationsMock.Verify(r => r.GetByUserIdAsync(42, 1, 20, default), Times.Once);
	}
}
