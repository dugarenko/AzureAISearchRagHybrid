using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Rag;

public partial class RagOrchestratorTests
{
	[Fact]
	public async Task ProcessQuestionAsync_ValidRequest_ShouldReturnSuccess()
	{
		SetupHappyPath();

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task ProcessQuestionAsync_ValidRequest_ShouldReturnAnswer()
	{
		SetupHappyPath();

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.Value.Answer.Should().Be("Answer text");
	}

	[Fact]
	public async Task ProcessQuestionAsync_ValidRequest_ShouldReturnSources()
	{
		SetupHappyPath();

		var result = await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		result.Value.Sources.Should().NotBeEmpty();
	}

	[Fact]
	public async Task ProcessQuestionAsync_ShouldCallEmbeddingServiceOnce()
	{
		SetupHappyPath();

		await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		_embeddingMock.Verify(e => e.GenerateEmbeddingAsync(
			"What is Azure AI Search?", "text-embedding-ada-002", default), Times.Once);
	}

	[Fact]
	public async Task ProcessQuestionAsync_ShouldCallHybridSearchWithCorrectIndex()
	{
		SetupHappyPath();

		await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		_searchMock.Verify(s => s.HybridSearchAsync(
			It.IsAny<string>(), It.IsAny<float[]>(), "test-index", It.IsAny<int>(), It.IsAny<string?>(), default), Times.Once);
	}

	[Fact]
	public async Task ProcessQuestionAsync_ShouldCallChatServiceOnce()
	{
		SetupHappyPath();

		await _orchestrator.ProcessQuestionAsync(BuildRequest(), default);

		_chatMock.Verify(c => c.CompleteAsync(
			It.IsAny<IReadOnlyList<ChatMessage>>(), "gpt-4", It.IsAny<decimal>(), It.IsAny<int>(), default), Times.Once);
	}
}
