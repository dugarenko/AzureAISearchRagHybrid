namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Reprezentuje fragment dokumentu przechowywany i pobierany z Azure AI Search.
/// </summary>
public class SearchDocument
{
	/// <summary>
	/// Unikalny identyfikator fragmentu w indeksie (np. "docId_chunkIndex").
	/// </summary>
	public string Id { get; set; } = string.Empty;

	/// <summary>
	/// Identyfikator nadrzędnego <see cref="AzureAISearchRagHybrid.Core.Entities.SourceDocument"/>.
	/// </summary>
	public string SourceDocumentId { get; set; } = string.Empty;

	/// <summary>
	/// Tytuł dokumentu (dziedziczony z dokumentu nadrzędnego).
	/// </summary>
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Tekstowa zawartość fragmentu.
	/// </summary>
	public string Content { get; set; } = string.Empty;

	/// <summary>
	/// Gęsty wektor osadzenia pola <see cref="Content"/> używany przy wyszukiwaniu wektorowym.
	/// </summary>
	public float[]? ContentVector { get; set; }

	/// <summary>
	/// Opcjonalna klasyfikacja kategorii.
	/// </summary>
	public string? Category { get; set; }

	/// <summary>
	/// Etykieta typu źródła (np. "database", "filesystem").
	/// </summary>
	public string? SourceType { get; set; }

	/// <summary>
	/// Kod języka (np. "en", "pl").
	/// </summary>
	public string? Language { get; set; }

	/// <summary>
	/// Tagi oddzielone przecinkami, dziedziczone z dokumentu nadrzędnego.
	/// </summary>
	public string? Tags { get; set; }

	/// <summary>
	/// Indeks liczonhy od zera tego fragmentu w obrębie dokumentu nadrzędnego.
	/// </summary>
	public int ChunkIndex { get; set; }

	/// <summary>
	/// Znacznik czasu ostatniej aktualizacji fragmentu.
	/// </summary>
	public DateTime UpdatedAt { get; set; }

	/// <summary>
	/// Whether the document chunk is active and searchable.
	/// </summary>
	public bool IsActive { get; set; } = true;

	/// <summary>
	/// Hybrid search score (populated only on retrieval, not stored in the index).
	/// </summary>
	public double? Score { get; set; }
}
