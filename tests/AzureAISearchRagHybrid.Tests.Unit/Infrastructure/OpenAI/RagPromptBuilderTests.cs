using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Infrastructure.OpenAI;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.OpenAI;

public partial class RagPromptBuilderTests
{
	private readonly RagPromptBuilder _builder;

	public RagPromptBuilderTests()
	{
		var localizerMock = new Mock<IStringLocalizer<SharedResources>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, GetTemplate(name)));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] args) =>
				new LocalizedString(name, string.Format(GetTemplate(name), args)));
		_builder = new RagPromptBuilder(localizerMock.Object);
	}

	private static string GetTemplate(string name) => name switch
	{
		nameof(SharedResources.Rag_ContextHeader) => "=== KONTEKST ZE ŹRÓDEŁ ===",
		nameof(SharedResources.Rag_ContextSourceLabel) => "[ŹRÓDŁO {0}]: {1}",
		nameof(SharedResources.Rag_ContextFooter) => "=== KONIEC KONTEKSTU ===",
		nameof(SharedResources.Rag_ContextInstruction) => "Odpowiadaj WYŁĄCZNIE na podstawie powyższych źródeł.",
		_ => name
	};


	private static SearchDocument BuildSource(int index = 0, string title = "Test Doc", string content = "Content text")
	{
		return new SearchDocument
		{
			Id = $"doc{index}_0",
			SourceDocumentId = $"doc{index}",
			Title = title,
			Content = content,
			Score = 0.9,
			ChunkIndex = 0
		};
	}

	private static IReadOnlyList<SearchDocument> BuildSources(int count)
	{
		return Enumerable.Range(0, count)
			.Select(i => BuildSource(i, $"Document {i + 1}", $"Content of document {i + 1}."))
			.ToList();
	}

	private static IReadOnlyList<ChatMessage> BuildConversationHistory(int count = 2)
	{
		var messages = new List<ChatMessage>();
		for (int i = 0; i < count; i++)
		{
			messages.Add(new ChatMessage(i % 2 == 0 ? MessageRole.User : MessageRole.Assistant,
				$"Message {i + 1}"));
		}
		return messages;
	}
}
