using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Rag;

public partial class RagOrchestratorTests
{
	[Fact]
	public async Task ProcessQuestionAsync_NullSettings_ShouldReturnNotFound()
	{
		var request = new RagRequest
		{
			ConversationId = 1,
			UserId = 42,
			Question = "Test?",
			RagSettings = null,
			PromptTemplate = BuildTemplate()
		};

		var result = await _orchestrator.ProcessQuestionAsync(request, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task ProcessQuestionAsync_NullSearchIndex_ShouldReturnNotFound()
	{
		var settings = BuildSettings();
		settings.SearchIndex = null!;
		var request = BuildRequest(settings: settings);

		var result = await _orchestrator.ProcessQuestionAsync(request, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task ProcessQuestionAsync_NullChatModel_ShouldReturnNotFound()
	{
		var settings = BuildSettings();
		settings.ChatModel = null!;
		var request = BuildRequest(settings: settings);

		var result = await _orchestrator.ProcessQuestionAsync(request, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task ProcessQuestionAsync_NullEmbeddingModel_ShouldReturnNotFound()
	{
		var settings = BuildSettings();
		settings.EmbeddingModel = null!;
		var request = BuildRequest(settings: settings);

		var result = await _orchestrator.ProcessQuestionAsync(request, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task ProcessQuestionAsync_NullSystemPrompt_ShouldReturnNotFound()
	{
		var template = BuildTemplate();
		template.SystemPrompt = null!;
		var request = BuildRequest(template: template);

		_embeddingMock
			.Setup(e => e.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<float[]>([0.1f]));

		var result = await _orchestrator.ProcessQuestionAsync(request, default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task ProcessQuestionAsync_EmbeddingFails_ShouldReturnFailure()
	{
		_embeddingMock
			.Setup(e => e.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Failure<float[]>(Error.ExternalServiceError("OpenAI", "rate limit")));

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.IsFailure.Should().BeTrue();
	}

	[Fact]
	public async Task ProcessQuestionAsync_SearchFails_ShouldReturnFailure()
	{
		_embeddingMock
			.Setup(e => e.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<float[]>([0.1f]));

		_searchMock
			.Setup(s => s.HybridSearchAsync(It.IsAny<string>(), It.IsAny<float[]>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Failure<IReadOnlyList<SearchDocument>>(Error.ExternalServiceError("Search", "timeout")));

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.IsFailure.Should().BeTrue();
	}

	[Fact]
	public async Task ProcessQuestionAsync_ChatFails_ShouldReturnFailure()
	{
		_embeddingMock
			.Setup(e => e.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<float[]>([0.1f]));

		_searchMock
			.Setup(s => s.HybridSearchAsync(It.IsAny<string>(), It.IsAny<float[]>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Success<IReadOnlyList<SearchDocument>>([]));

		_promptBuilderMock
			.Setup(p => p.BuildRagPrompt(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<SearchDocument>>(), It.IsAny<IReadOnlyList<ChatMessage>?>()))
			.Returns([]);

		_chatMock
			.Setup(c => c.CompleteAsync(It.IsAny<IReadOnlyList<ChatMessage>>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(Result.Failure<ChatCompletionResult>(Error.ExternalServiceError("OpenAI", "chat error")));

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.IsFailure.Should().BeTrue();
	}
}
