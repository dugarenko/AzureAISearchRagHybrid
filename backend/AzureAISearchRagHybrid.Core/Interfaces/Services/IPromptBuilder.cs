using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Buduje ustrukturyzowane listy wiadomości czatu dla żądań RAG.
/// </summary>
public interface IPromptBuilder
{
	/// <summary>
	/// Buduje uporządkowaną listę wiadomości czatu gotową do wysłania do endpointu uzupełniania.
	/// Wstrzykuje pobrane dokumenty źródłowe jako kontekst do promptu systemowego lub użytkownika.
	/// </summary>
	/// <param name="systemPrompt">Bazowy prompt systemowy (z szablonu lub nadpisania).</param>
	/// <param name="userQuestion">Nieprzetworzone pytanie użytkownika.</param>
	/// <param name="sources">Pobrane fragmenty dokumentów wstrzykiwane jako kontekst ugruntowania.</param>
	/// <param name="conversationHistory">Opcjonalne wcześniejsze tury konwersacji (od najstarszej).</param>
	IReadOnlyList<ChatMessage> BuildRagPrompt(
		string systemPrompt,
		string userQuestion,
		IReadOnlyList<SearchDocument> sources,
		IReadOnlyList<ChatMessage>? conversationHistory = null);

	/// <summary>
	/// Formatuje pojedynczy fragment dokumentu źródłowego za pomocą podanego szablonu kontekstu.
	/// Obsługuje symbole zastpcæze: {title}, {content}, {score}, {index}.
	/// </summary>
	string FormatSourceContext(SearchDocument document, string contextTemplate, int index);

	/// <summary>
	/// Buduje połączony blok kontekstu ze wszystkich dokumentów źródłowych.
	/// </summary>
	string BuildContextBlock(IReadOnlyList<SearchDocument> sources, string contextTemplate);
}
