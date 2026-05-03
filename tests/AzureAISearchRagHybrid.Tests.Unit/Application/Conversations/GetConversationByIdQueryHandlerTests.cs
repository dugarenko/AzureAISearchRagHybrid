using AzureAISearchRagHybrid.Application.Conversations.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class GetConversationByIdQueryHandlerTests
{
	private readonly Mock<IConversationRepository> _conversationsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetConversationByIdQueryHandler _handler;

	public GetConversationByIdQueryHandlerTests()
	{
		_handler = new GetConversationByIdQueryHandler(_conversationsMock.Object, _currentUserMock.Object);
	}

	private void SetupUser(int userId, bool isAdmin = false)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(isAdmin);
	}

	private static Conversation BuildConversation(int id, int userId = 1, bool isDeleted = false) => new()
	{
		Id = id,
		UserId = userId,
		Title = $"Conv {id}",
		IsDeleted = isDeleted,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "user"
	};
}
