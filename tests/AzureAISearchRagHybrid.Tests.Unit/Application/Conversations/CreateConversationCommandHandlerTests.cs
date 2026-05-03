using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class CreateConversationCommandHandlerTests
{
	private readonly Mock<IConversationRepository> _conversationRepoMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly CreateConversationCommandHandler _handler;

	public CreateConversationCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<SharedResources>>();
		localizer.Setup(l => l[nameof(SharedResources.Conversation_DefaultTitle)])
			.Returns(new LocalizedString(nameof(SharedResources.Conversation_DefaultTitle), "Nowa rozmowa"));

		_handler = new CreateConversationCommandHandler(
			_conversationRepoMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupUser(int userId = 5, string email = "user@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private void SetupRepoAdd()
	{
		_conversationRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Conversation>(), default))
			.ReturnsAsync((Conversation c, CancellationToken _) => c);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
	}
}
