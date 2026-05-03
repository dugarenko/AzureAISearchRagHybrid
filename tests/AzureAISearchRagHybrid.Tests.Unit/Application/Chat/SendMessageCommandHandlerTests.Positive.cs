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
	public async Task Handle_ValidCommand_ShouldReturnSuccessWithAnswer()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragResponse = BuildRagResponse("Oto odpowiedź na pytanie.");

		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(ragResponse));
		_conversationRepoMock.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
		_conversationRepoMock.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Co to jest Azure AI Search?"), CancellationToken.None);

		result.IsSuccess.Should().BeTrue();
		result.Value.Answer.Should().Be("Oto odpowiedź na pytanie.");
		result.Value.ConversationId.Should().Be(ConversationId);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnSourcesInResponse()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragResponse = BuildRagResponse();

		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(ragResponse));
		_conversationRepoMock.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
		_conversationRepoMock.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

		var result = await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie testowe"), CancellationToken.None);

		result.IsSuccess.Should().BeTrue();
		result.Value.Sources.Should().NotBeEmpty();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldCallRagOrchestratorOnce()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragResponse = BuildRagResponse();

		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(ragResponse));
		_conversationRepoMock.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
		_conversationRepoMock.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

		await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie testowe"), CancellationToken.None);

		_ragOrchestratorMock.Verify(
			o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldCallSaveChangesAsync()
	{
		SetupAuthenticatedUser();
		var conversation = BuildActiveConversation();
		var ragResponse = BuildRagResponse();

		_conversationRepoMock
			.Setup(r => r.GetWithMessagesAsync(ConversationId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(conversation);
		_ragSettingsRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultRagSettings());
		_promptTemplateRepoMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BuildDefaultPromptTemplate());
		_ragOrchestratorMock
			.Setup(o => o.ProcessQuestionAsync(It.IsAny<RagRequest>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(ragResponse));
		_conversationRepoMock.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
		_conversationRepoMock.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		_conversationRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

		await _handler.Handle(new SendMessageCommand(ConversationId, "Pytanie testowe"), CancellationToken.None);

		_conversationRepoMock.Verify(
			r => r.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()),
			Times.Once);
	}
}
