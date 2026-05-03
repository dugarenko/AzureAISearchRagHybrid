using AzureAISearchRagHybrid.Application.Conversations.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class GetConversationsQueryHandlerTests
{
	private readonly Mock<IConversationRepository> _conversationsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetConversationsQueryHandler _handler;

	public GetConversationsQueryHandlerTests()
	{
		_handler = new GetConversationsQueryHandler(_conversationsMock.Object, _currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
	}

	private static Conversation BuildConversation(int id, int userId = 1) => new()
	{
		Id = id,
		UserId = userId,
		Title = $"Conversation {id}",
		IsDeleted = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "user"
	};
}
