using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Conversations;

public partial class CreateConversationCommandHandlerTests
{
	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldReturnSuccess()
	{
		SetupUser();
		SetupRepoAdd();

		var result = await _handler.Handle(new CreateConversationCommand("My title"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_WithTitle_ShouldPreserveTitle()
	{
		SetupUser();
		SetupRepoAdd();

		var result = await _handler.Handle(new CreateConversationCommand("My Conversation"), default);

		result.Value.Title.Should().Be("My Conversation");
	}

	[Fact]
	public async Task Handle_WithWhitespaceTitle_ShouldUseDefaultTitle()
	{
		SetupUser();
		SetupRepoAdd();

		var result = await _handler.Handle(new CreateConversationCommand("   "), default);

		result.Value.Title.Should().Be("Nowa rozmowa");
	}

	[Fact]
	public async Task Handle_WithNullTitle_ShouldUseDefaultTitle()
	{
		SetupUser();
		SetupRepoAdd();

		var result = await _handler.Handle(new CreateConversationCommand(null), default);

		result.Value.Title.Should().Be("Nowa rozmowa");
	}

	[Fact]
	public async Task Handle_ShouldCallSaveChanges()
	{
		SetupUser();
		SetupRepoAdd();

		await _handler.Handle(new CreateConversationCommand("Test"), default);

		_conversationRepoMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}

	[Fact]
	public async Task Handle_ShouldCallAddAsync()
	{
		SetupUser();
		SetupRepoAdd();

		await _handler.Handle(new CreateConversationCommand("Test"), default);

		_conversationRepoMock.Verify(r => r.AddAsync(It.IsAny<Conversation>(), default), Times.Once);
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(5);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);

		Conversation? captured = null;
		_conversationRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Conversation>(), default))
			.Callback<Conversation, CancellationToken>((c, _) => captured = c)
			.ReturnsAsync((Conversation c, CancellationToken _) => c);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new CreateConversationCommand("Test"), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldSetCreatedAt()
	{
		var before = DateTime.UtcNow;
		SetupUser();
		Conversation? captured = null;
		_conversationRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Conversation>(), default))
			.Callback<Conversation, CancellationToken>((c, _) => captured = c)
			.ReturnsAsync((Conversation c, CancellationToken _) => c);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new CreateConversationCommand("Test"), default);

		captured!.CreatedAt.Should().BeOnOrAfter(before);
	}
}
