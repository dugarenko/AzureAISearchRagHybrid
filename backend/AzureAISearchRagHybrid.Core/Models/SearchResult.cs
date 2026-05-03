namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Opakowuje kolekcję wyników wyszukiwania wraz z zagregowanymi metadanymi.
/// </summary>
public class SearchResult
{
	/// <summary>
	/// Pobrane i uszeregowane fragmenty dokumentów.
	/// </summary>
	public IReadOnlyList<SearchDocument> Documents { get; set; } = Array.Empty<SearchDocument>();

	/// <summary>
	/// Liczba dokumentów odpowiadających zapytaniu (przed przycinem do top-k).
	/// </summary>
	public long TotalCount { get; set; }

	/// <summary>
	/// Nazwa indeksu, który był odpytywany.
	/// </summary>
	public string IndexName { get; set; } = string.Empty;

	/// <summary>
	/// Czas wykonania zapytania przez usługę wyszukiwania.
	/// </summary>
	public TimeSpan SearchDuration { get; set; }

	/// <summary>
	/// Określa, czy wynik zawiera oceny z ponownego rankowania wektorowego.
	/// </summary>
	public bool IsHybrid { get; set; }
}
