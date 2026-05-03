using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.OpenAI;

public partial class RagPromptBuilderTests
{
	[Fact]
	public void BuildRagPrompt_WithoutSources_ShouldReturnOnlySystemAndUserMessages()
	{
		// Arrange
		var emptySources = Array.Empty<SearchDocument>();
		const string systemPrompt = "System prompt";
		const string question = "User question";

		// Act
		var messages = _builder.BuildRagPrompt(systemPrompt, question, emptySources);

		// Assert
		messages.Should().HaveCount(2);
		messages[0].Role.Should().Be(MessageRole.System);
		messages[1].Role.Should().Be(MessageRole.User);
	}

	[Fact]
	public void BuildRagPrompt_WithoutSources_ShouldNotIncludeContextMessage()
	{
		// Arrange
		var emptySources = Array.Empty<SearchDocument>();

		// Act
		var messages = _builder.BuildRagPrompt("Prompt", "Pytanie?", emptySources);

		// Assert
		messages.Should().NotContain(m => m.Content.Contains("KONTEKST ZE ŹRÓDEŁ"));
	}

	[Fact]
	public void BuildRagPrompt_WithNullHistory_ShouldNotThrow()
	{
		// Arrange
		var sources = BuildSources(1);

		// Act
		var act = () => _builder.BuildRagPrompt("System", "Pytanie?", sources, null);

		// Assert
		act.Should().NotThrow();
	}

	[Fact]
	public void BuildContextBlock_WithEmptySources_ShouldReturnEmptyString()
	{
		// Arrange
		var emptySources = Array.Empty<SearchDocument>();

		// Act
		var result = _builder.BuildContextBlock(emptySources, "{title}: {content}");

		// Assert
		result.Should().BeEmpty();
	}
}
