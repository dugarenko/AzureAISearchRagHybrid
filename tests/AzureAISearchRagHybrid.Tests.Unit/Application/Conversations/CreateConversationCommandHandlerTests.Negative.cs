using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class CreateConversationCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(new CreateConversationCommand("Test"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NotAuthenticated_ShouldNotCallAddAsync()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		await _handler.Handle(new CreateConversationCommand("Test"), default);

		_conversationRepoMock.Verify(r => r.AddAsync(It.IsAny<Conversation>(), default), Times.Never);
	}
}
