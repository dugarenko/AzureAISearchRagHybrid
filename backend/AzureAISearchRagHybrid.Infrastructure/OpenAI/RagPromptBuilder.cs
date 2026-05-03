using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using System.Text;

namespace AzureAISearchRagHybrid.Infrastructure.OpenAI;

/// <summary>
/// Budowniczy promptu RAG, składający wiadomości konwersacji w kolejności:
/// prompt systemowy → historia konwersacji → kontekst dokumentów → pytanie użytkownika.
/// </summary>
public class RagPromptBuilder : IPromptBuilder
{
	private readonly IStringLocalizer<SharedResources> _localizer;

	/// <summary>
	/// Inicjalizuje budowniczego promptu RAG.
	/// </summary>
	/// <param name="localizer">Lokalizator współdzielonych zasobów tekstowych.</param>
	public RagPromptBuilder(IStringLocalizer<SharedResources> localizer)
	{
		_localizer = localizer;
	}

	/// <summary>
	/// Buduje pełną listę wiadomości dla modelu językowego według wzorca RAG.
	/// Dołącza do 10 ostatnich wiadomości z historii konwersacji.
	/// </summary>
	/// <param name="systemPrompt">Prompt systemowy definiujący zachowanie modelu.</param>
	/// <param name="userQuestion">Pytanie użytkownika.</param>
	/// <param name="sources">Dokumenty źródłowe znalezione przez wyszukiwanie hybrydowe.</param>
	/// <param name="conversationHistory">Opcjonalna historia konwersacji.</param>
	/// <returns>Lista wiadomości gotowych do przekazania do modelu językowego.</returns>
	public IReadOnlyList<ChatMessage> BuildRagPrompt(
		string systemPrompt,
		string userQuestion,
		IReadOnlyList<SearchDocument> sources,
		IReadOnlyList<ChatMessage>? conversationHistory = null)
	{
		var messages = new List<ChatMessage>();

		// 1. System message
		messages.Add(new ChatMessage { Role = MessageRole.System, Content = systemPrompt });

		// 2. Conversation history (last 10 messages)
		if (conversationHistory?.Count > 0)
		{
			messages.AddRange(conversationHistory.TakeLast(10));
		}

		// 3. Context from sources
		if (sources.Count > 0)
		{
			var contextBuilder = new StringBuilder();
			contextBuilder.AppendLine(_localizer[nameof(SharedResources.Rag_ContextHeader)]);

			for (int i = 0; i < sources.Count; i++)
			{
				contextBuilder.AppendLine(_localizer[nameof(SharedResources.Rag_ContextSourceLabel), i + 1, sources[i].Title]);
				contextBuilder.AppendLine(sources[i].Content);
				contextBuilder.AppendLine();
			}

			contextBuilder.AppendLine(_localizer[nameof(SharedResources.Rag_ContextFooter)]);
			contextBuilder.AppendLine(_localizer[nameof(SharedResources.Rag_ContextInstruction)]);

			messages.Add(new ChatMessage { Role = MessageRole.System, Content = contextBuilder.ToString() });
		}

		// 4. User question
		messages.Add(new ChatMessage { Role = MessageRole.User, Content = userQuestion });

		return messages.AsReadOnly();
	}

	/// <summary>
	/// Formatuje pojedynczy dokument źródłowy zgodnie z podanym szablonem kontekstu,
	/// podmieniając znaczniki <c>{title}</c>, <c>{content}</c>, <c>{score}</c> i <c>{index}</c>.
	/// </summary>
	public string FormatSourceContext(SearchDocument document, string contextTemplate, int index)
	{
		return contextTemplate
			.Replace("{title}", document.Title)
			.Replace("{content}", document.Content)
			.Replace("{score}", document.Score?.ToString("F4", System.Globalization.CultureInfo.InvariantCulture) ?? "N/A")
			.Replace("{index}", (index + 1).ToString());
	}

	/// <summary>
	/// Buduje blok kontekstu z listy dokumentów źródłowych na podstawie podanego szablonu.
	/// Zwraca pusty ciąg znaków, gdy lista dokumentów jest pusta.
	/// </summary>
	public string BuildContextBlock(IReadOnlyList<SearchDocument> sources, string contextTemplate)
	{
		if (sources.Count == 0)
			return string.Empty;

		var sb = new StringBuilder();
		for (int i = 0; i < sources.Count; i++)
		{
			sb.AppendLine(FormatSourceContext(sources[i], contextTemplate, i));
		}

		return sb.ToString();
	}
}
