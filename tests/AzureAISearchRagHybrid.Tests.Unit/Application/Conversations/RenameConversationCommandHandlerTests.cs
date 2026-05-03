using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class RenameConversationCommandHandlerTests
{
	private readonly Mock<IConversationRepository> _conversationsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly RenameConversationCommandHandler _handler;

	public RenameConversationCommandHandlerTests()
	{
		_handler = new RenameConversationCommandHandler(
			_conversationsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);
	}

	private void SetupAdminUser(int userId = 99)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static Conversation BuildConversation(int id = 1, int userId = 1, bool isDeleted = false) => new()
	{
		Id = id,
		UserId = userId,
		Title = "Old Title",
		IsDeleted = isDeleted,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "test"
	};
}
