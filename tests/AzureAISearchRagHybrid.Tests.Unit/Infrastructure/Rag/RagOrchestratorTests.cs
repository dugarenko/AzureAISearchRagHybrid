using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Infrastructure.Rag;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Globalization;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Rag;

public partial class RagOrchestratorTests
{
	private readonly Mock<IEmbeddingService> _embeddingMock = new();
	private readonly Mock<ISearchService> _searchMock = new();
	private readonly Mock<IPromptBuilder> _promptBuilderMock = new();
	private readonly Mock<IChatCompletionService> _chatMock = new();
	private readonly Mock<ILogLocalizationService> _logLocalizationMock = new();
	private readonly RagOrchestrator _orchestrator;

	public RagOrchestratorTests()
	{
		_logLocalizationMock
			.Setup(x => x.GetCultureAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(new CultureInfo("en"));

		_orchestrator = new RagOrchestrator(
			_embeddingMock.Object,
			_searchMock.Object,
			_promptBuilderMock.Object,
			_chatMock.Object,
			Mock.Of<ILogger<RagOrchestrator>>(),
			_logLocalizationMock.Object);
	}


	private static RagSetting BuildSettings()
	{
		return new RagSetting
		{
			Id = 1,
			TopK = 5,
			Temperature = 0.7m,
			MaxTokens = 1000,
			SearchIndex = new SearchIndex { Id = 1, Name = "test-index" },
			ChatModel = new AiModel { Id = 1, Name = "gpt-4" },
			EmbeddingModel = new AiModel { Id = 2, Name = "text-embedding-ada-002" }
		};
	}

	private static PromptTemplate BuildTemplate()
	{
		return new PromptTemplate
		{
			Id = 1,
			SystemPrompt = "You are a helpful assistant.",
			ContextTemplate = "[{index}]: {title}\n{content}",
			IsDefault = true,
			IsActive = true
		};
	}

	private static RagRequest BuildRequest(RagSetting? settings = null, PromptTemplate? template = null)
	{
		return new RagRequest
		{
			ConversationId = 1,
			UserId = 42,
			Question = "What is Azure AI Search?",
			RagSettings = settings ?? BuildSettings(),
			PromptTemplate = template ?? BuildTemplate()
		};
	}

	private static ChatCompletionResult BuildChatResult(string content = "Answer text")
	{
		return new ChatCompletionResult
		{
			Content = content,
			TokensUsed = 100,
			FinishReason = "stop",
			ModelId = "gpt-4"
		};
	}

	private void SetupHappyPath(float[]? embedding = null, IReadOnlyList<SearchDocument>? sources = null)
	{
		var emb = embedding ?? [0.1f, 0.2f];
		var src = sources ?? [new SearchDocument { Id = "doc1_0", Title = "Doc", Content = "Content" }];

		_embeddingMock
			.Setup(e => e.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<float[]>(emb));

		_searchMock
			.Setup(s => s.HybridSearchAsync(It.IsAny<string>(), It.IsAny<float[]>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<IReadOnlyList<SearchDocument>>(src));

		_promptBuilderMock
			.Setup(p => p.BuildRagPrompt(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<SearchDocument>>(), It.IsAny<IReadOnlyList<ChatMessage>?>()))
			.Returns([new ChatMessage(Core.Enums.MessageRole.User, "prompt")]);

		_chatMock
			.Setup(c => c.CompleteAsync(It.IsAny<IReadOnlyList<ChatMessage>>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success(BuildChatResult()));
	}
}
