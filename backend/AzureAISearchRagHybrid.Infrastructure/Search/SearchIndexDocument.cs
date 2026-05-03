using System.Text.Json.Serialization;

namespace AzureAISearchRagHybrid.Infrastructure.Search;

/// <summary>
/// Silnie typowany model deserializacji wyników Azure AI Search.
/// Nazwy pól odpowiadają schematowi camelCase indeksu — definicję autorytawną
/// (w tym wymiary wektora z konfiguracji) zawiera <see cref="SearchIndexSchemaBuilder"/>.
/// </summary>
public class SearchIndexDocument
{
	/// <summary>Unikalny identyfikator dokumentu w indeksie (klucz).</summary>
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	/// <summary>Identyfikator dokumentu źródłowego w bazie danych.</summary>
	[JsonPropertyName("sourceDocumentId")]
	public string SourceDocumentId { get; set; } = string.Empty;

	/// <summary>Tytuł dokumentu.</summary>
	[JsonPropertyName("title")]
	public string Title { get; set; } = string.Empty;

	/// <summary>Treść fragmentu dokumentu (chunk) używana do wyszukiwania pełnotekstowego.</summary>
	[JsonPropertyName("content")]
	public string Content { get; set; } = string.Empty;

	/// <summary>Wektor embeddingu treści używany do wyszukiwania semantycznego (kNN).</summary>
	[JsonPropertyName("contentVector")]
	public IReadOnlyList<float> ContentVector { get; set; } = [];

	/// <summary>Opcjonalna kategoria dokumentu używana do filtrowania i fasetowania.</summary>
	[JsonPropertyName("category")]
	public string? Category { get; set; }

	/// <summary>Opcjonalny typ źródła dokumentu (np. Manual, SharePoint).</summary>
	[JsonPropertyName("sourceType")]
	public string? SourceType { get; set; }

	/// <summary>Opcjonalny kod języka dokumentu (np. pl, en).</summary>
	[JsonPropertyName("language")]
	public string? Language { get; set; }

	/// <summary>Opcjonalne tagi dokumentu w formacie tekstowym.</summary>
	[JsonPropertyName("tags")]
	public string? Tags { get; set; }

	/// <summary>Indeks fragmentu (chunk) w ramach dokumentu źródłowego (od 0).</summary>
	[JsonPropertyName("chunkIndex")]
	public int ChunkIndex { get; set; }

	/// <summary>Data i godzina ostatniej aktualizacji dokumentu.</summary>
	[JsonPropertyName("updatedAt")]
	public DateTimeOffset UpdatedAt { get; set; }

	/// <summary>Określa, czy dokument jest aktywny i powinien pojawiać się w wynikach wyszukiwania.</summary>
	[JsonPropertyName("isActive")]
	public bool IsActive { get; set; }
}
