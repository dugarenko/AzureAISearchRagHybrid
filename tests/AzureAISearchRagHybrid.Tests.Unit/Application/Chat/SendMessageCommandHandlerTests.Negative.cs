using AzureAISearchRagHybrid.Application.Chat.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Chat;

public partial class SendMessageCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorizedError()
	{
		_currentUserServiceMock.Setup(s => s.IsAuthenticated).Returns(false);
		_currentUserServiceMock.Setup(s => s.UserId).Returns((int?)null);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_ConversationNotFound_ShouldReturnNotFoundError()
	{
		SetupAuthenticatedUser();
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync((Conversation?)null);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_ConversationSoftDeleted_ShouldReturnNotFoundError()
	{
		SetupAuthenticatedUser();
		var deletedConversation = BuildActiveConversation();
		deletedConversation.IsDeleted = true;
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(deletedConversation);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_ConversationOwnedByDifferentUser_ShouldReturnForbidden()
	{
		SetupAuthenticatedUser(userId: 42);
		var conversation = BuildActiveConversation(userId: 99);
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_RagOrchestratorFails_ShouldReturnFailure()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragError = Error.ExternalServiceError("OpenAI", "Rate limit exceeded");
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Failure<RagResponse>(ragError));

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.ExternalService);
	}

	[Fact]
	public async Task Handle_RagOrchestratorFails_ShouldNotCallSaveChanges()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragError = Error.ExternalServiceTimeout("OpenAI");
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Failure<RagResponse>(ragError));

		await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		_conversationRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_NoDefaultRagSettings_ShouldReturnNotFound()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock
			.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync((RagSetting?)null);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NoDefaultPromptTemplate_ShouldReturnNotFound()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock
			.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync((PromptTemplate?)null);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie"), CancellationToken.None);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
