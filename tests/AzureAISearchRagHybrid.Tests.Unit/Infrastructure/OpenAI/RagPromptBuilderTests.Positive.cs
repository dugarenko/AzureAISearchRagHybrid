using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.OpenAI;

public partial class RagPromptBuilderTests
{
	[Fact]
	public void BuildRagPrompt_WithSources_FirstMessageShouldBeSystemWithSystemPrompt()
	{
		// Arrange
		var sources = BuildSources(2);
		const string systemPrompt = "You are a helpful assistant.";
		const string question = "Co to jest Azure AI Search?";

		// Act
		var messages = _builder.BuildRagPrompt(systemPrompt, question, sources);

		// Assert
		messages.Should().NotBeEmpty();
		messages[0].Role.Should().Be(MessageRole.System);
		messages[0].Content.Should().Be(systemPrompt);
	}

	[Fact]
	public void BuildRagPrompt_WithSources_LastMessageShouldBeUserQuestion()
	{
		// Arrange
		var sources = BuildSources(1);
		const string question = "Jak działa wyszukiwanie hybrydowe?";

		// Act
		var messages = _builder.BuildRagPrompt("System prompt", question, sources);

		// Assert
		messages.Last().Role.Should().Be(MessageRole.User);
		messages.Last().Content.Should().Be(question);
	}

	[Fact]
	public void BuildRagPrompt_WithSources_ShouldIncludeContextMessageWithSourceLabel()
	{
		// Arrange
		var sources = new List<SearchDocument>
		{
			BuildSource(0, "Azure Docs", "Azure AI Search jest usługą.")
		};

		// Act
		var messages = _builder.BuildRagPrompt("Prompt", "Pytanie?", sources);

		// Assert
		var contextMessage = messages.FirstOrDefault(m =>
			m.Role == MessageRole.System && m.Content.Contains("ŹRÓDŁO"));

		contextMessage.Should().NotBeNull();
		contextMessage!.Content.Should().Contain("[ŹRÓDŁO 1]");
	}

	[Fact]
	public void BuildRagPrompt_WithMultipleSources_ShouldNumberThemSequentially()
	{
		// Arrange
		var sources = BuildSources(3);

		// Act
		var messages = _builder.BuildRagPrompt("System", "Pytanie?", sources);

		// Assert
		var contextMessage = messages.First(m =>
			m.Role == MessageRole.System && m.Content.Contains("ŹRÓDŁO"));

		contextMessage.Content.Should().Contain("[ŹRÓDŁO 1]");
		contextMessage.Content.Should().Contain("[ŹRÓDŁO 2]");
		contextMessage.Content.Should().Contain("[ŹRÓDŁO 3]");
	}

	[Fact]
	public void BuildRagPrompt_WithSources_ContextShouldContainSourceTitles()
	{
		// Arrange
		var sources = new List<SearchDocument>
		{
			BuildSource(0, "Tytuł dokumentu A", "Treść A"),
			BuildSource(1, "Tytuł dokumentu B", "Treść B")
		};

		// Act
		var messages = _builder.BuildRagPrompt("Prompt", "Pytanie?", sources);

		// Assert
		var contextMsg = messages.First(m =>
			m.Role == MessageRole.System && m.Content.Contains("ŹRÓDŁO"));

		contextMsg.Content.Should().Contain("Tytuł dokumentu A");
		contextMsg.Content.Should().Contain("Tytuł dokumentu B");
	}

	[Fact]
	public void BuildRagPrompt_WithConversationHistory_ShouldIncludeHistoryMessages()
	{
		// Arrange
		var history = BuildConversationHistory(2);
		var sources = BuildSources(1);

		// Act
		var messages = _builder.BuildRagPrompt("System", "Nowe pytanie?", sources, history);

		// Assert
		// Historia powinna być wstrzyknięta - weryfikujemy że messages zawierają wiadomości z historii
		messages.Count.Should().BeGreaterThan(3); // system + history(2) + context + user
	}

	[Fact]
	public void BuildRagPrompt_WithConversationHistory_HistoryShouldBeBeforeContextAndQuestion()
	{
		// Arrange
		var historyMessage = new ChatMessage(MessageRole.User, "Poprzednie pytanie");
		var history = new List<ChatMessage> { historyMessage };
		var sources = BuildSources(1);

		// Act
		var messages = _builder.BuildRagPrompt("System", "Nowe pytanie?", sources, history);

		// Assert
		// System (0), History (1), Context (2), User question (last)
		var systemIdx = messages.ToList().FindIndex(m => m.Role == MessageRole.System && m.Content == "System");
		var historyIdx = messages.ToList().FindIndex(m => m.Content == "Poprzednie pytanie");
		var questionIdx = messages.Count - 1;

		historyIdx.Should().BeGreaterThan(systemIdx);
		historyIdx.Should().BeLessThan(questionIdx);
	}

	[Fact]
	public void BuildRagPrompt_WithLongHistory_ShouldTakeLast10Messages()
	{
		// Arrange - 15 wiadomości, powinno zostać przyjęte max 10
		var history = BuildConversationHistory(15);
		var sources = BuildSources(1);

		// Act
		var messages = _builder.BuildRagPrompt("System", "Pytanie?", sources, history);

		// Assert
		// system(1) + max_history(10) + context(1) + user(1) = 13
		messages.Count.Should().BeLessThanOrEqualTo(13);
	}

	[Fact]
	public void BuildRagPrompt_WithSources_ContextShouldHaveOpenAndCloseMarkers()
	{
		// Arrange
		var sources = BuildSources(1);

		// Act
		var messages = _builder.BuildRagPrompt("Prompt", "Pytanie?", sources);

		// Assert - źródła są w osobnej sekcji z markerami
		var contextMsg = messages.First(m =>
			m.Role == MessageRole.System && m.Content.Contains("ŹRÓDŁO"));

		contextMsg.Content.Should().Contain("=== KONTEKST ZE ŹRÓDEŁ ===");
		contextMsg.Content.Should().Contain("=== KONIEC KONTEKSTU ===");
	}

	[Fact]
	public void BuildRagPrompt_WithSources_SystemPromptAndContextShouldBeSeparateMessages()
	{
		// Arrange
		var sources = BuildSources(1);
		const string systemPrompt = "Jesteś pomocnym asystentem.";

		// Act
		var messages = _builder.BuildRagPrompt(systemPrompt, "Pytanie?", sources);

		// Assert - systemPrompt i kontekst to dwie oddzielne wiadomości System
		var systemMessages = messages.Where(m => m.Role == MessageRole.System).ToList();
		systemMessages.Should().HaveCountGreaterThanOrEqualTo(2);
		systemMessages[0].Content.Should().Be(systemPrompt);
		systemMessages[1].Content.Should().NotBe(systemPrompt);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(5)]
	public void BuildRagPrompt_VariousSourceCounts_ShouldHandleCorrectly(int sourceCount)
	{
		// Arrange
		var sources = BuildSources(sourceCount);

		// Act
		var messages = _builder.BuildRagPrompt("System prompt", "Pytanie?", sources);

		// Assert
		messages.Should().NotBeNull();
		messages.Should().NotBeEmpty();
		messages.First().Role.Should().Be(MessageRole.System);
		messages.Last().Role.Should().Be(MessageRole.User);

		if (sourceCount > 0)
		{
			messages.Should().Contain(m => m.Content.Contains("ŹRÓDŁO"));
		}
		else
		{
			messages.Should().NotContain(m => m.Content.Contains("KONTEKST ZE ŹRÓDEŁ"));
		}
	}

	[Fact]
	public void FormatSourceContext_ShouldReplaceAllPlaceholders()
	{
		// Arrange
		var doc = BuildSource(0, "Tytuł", "Treść dokumentu");
		doc.Score = 0.95;
		const string template = "[{index}] {title}: {content} (score: {score})";

		// Act
		var result = _builder.FormatSourceContext(doc, template, 0);

		// Assert
		result.Should().Contain("Tytuł");
		result.Should().Contain("Treść dokumentu");
		result.Should().Contain("[1]"); // index+1
		result.Should().Contain("0.9500");
	}

	[Fact]
	public void BuildContextBlock_WithSources_ShouldContainAllTitles()
	{
		// Arrange
		var sources = new List<SearchDocument>
		{
			BuildSource(0, "Doc A", "Content A"),
			BuildSource(1, "Doc B", "Content B")
		};

		// Act
		var result = _builder.BuildContextBlock(sources, "{title}: {content}");

		// Assert
		result.Should().Contain("Doc A");
		result.Should().Contain("Doc B");
	}
}
