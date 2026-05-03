using AzureAISearchRagHybrid.Application.Chat.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Chat;

public partial class SendMessageCommandHandlerTests
{
	private readonly Mock<IConversationRepository> _conversationRepoMock = new();
	private readonly Mock<IRagSettingsRepository> _ragSettingsRepoMock = new();
	private readonly Mock<IPromptTemplateRepository> _promptTemplateRepoMock = new();
	private readonly Mock<IRagOrchestrator> _ragOrchestratorMock = new();
	private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();

	private readonly SendMessageCommandHandler _handler;

	private const int UserId = 42;
	private const int ConversationId = 1;

	public SendMessageCommandHandlerTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ErrorMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_handler = new SendMessageCommandHandler(
			_conversationRepoMock.Object,
			_ragSettingsRepoMock.Object,
			_promptTemplateRepoMock.Object,
			_ragOrchestratorMock.Object,
			_currentUserServiceMock.Object,
			localizerMock.Object);
	}

	// -------------------------------------------------------------------------
	// Helpers
	// -------------------------------------------------------------------------

	private void SetupAuthenticatedUser(int userId = UserId, string email = "test@example.com")
	{
		_currentUserServiceMock.Setup(s => s.IsAuthenticated).Returns(true);
		_currentUserServiceMock.Setup(s => s.UserId).Returns(userId);
		_currentUserServiceMock.Setup(s => s.Email).Returns(email);
	}

	private Conversation BuildActiveConversation(int conversationId = ConversationId, int userId = UserId)
	{
		return new Conversation
		{
			Id = conversationId,
			UserId = userId,
			Title = "Test Conversation",
			IsDeleted = false,
			ConversationMessages = new List<ConversationMessage>()
		};
	}

	private RagSetting BuildDefaultRagSettings()
	{
		return new RagSetting
		{
			Id = 1,
			Name = "Default",
			ChunkSize = 512,
			ChunkOverlap = 64,
			TopK = 5,
			Temperature = 0.7m,
			MaxTokens = 1000,
			EmbeddingModelId = 1,
			EmbeddingModel = new AiModel { Id = 1, Name = "text-embedding-ada-002", TypeId = 2 },
			ChatModelId = 2,
			ChatModel = new AiModel { Id = 2, Name = "gpt-4", TypeId = 1 },
			SearchIndexId = 1,
			SearchIndex = new SearchIndex { Id = 1, Name = "docs-index" },
			IsDefault = true
		};
	}

	private PromptTemplate BuildDefaultPromptTemplate()
	{
		return new PromptTemplate
		{
			Id = 1,
			Name = "Default Template",
			SystemPrompt = "You are a helpful assistant.",
			ContextTemplate = "[ŹRÓDŁO {index}]: {title}\n{content}",
			IsDefault = true,
			IsActive = true
		};
	}

	private RagResponse BuildRagResponse(string answer = "Sample answer")
	{
		return new RagResponse
		{
			Answer = answer,
			Sources = new List<SearchDocument>
			{
				new SearchDocument
				{
					Id = "doc1_0",
					SourceDocumentId = "doc1",
					Title = "Azure AI Search Docs",
					Content = "Content about Azure AI Search.",
					Score = 0.95,
					SourceType = "azure-search"
				}
			},
			TokensUsed = 500,
			ProcessingTimeMs = 1200,
			ModelId = "gpt-4",
			FinishReason = "stop"
		};
	}
}
