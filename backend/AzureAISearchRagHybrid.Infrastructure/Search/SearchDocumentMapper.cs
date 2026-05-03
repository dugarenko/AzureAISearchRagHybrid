using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Infrastructure.Search;

/// <summary>
/// Mapper konwertujący dokumenty między modelem domenowym (<see cref="SearchDocument"/>)
/// a modelem indeksu (<see cref="SearchIndexDocument"/>) Azure AI Search.
/// </summary>
public static class SearchDocumentMapper
{
	/// <summary>
	/// Konwertuje model domenowy na model indeksu Azure AI Search gotowy do zaindeksowania.
	/// </summary>
	/// <param name="doc">Dokument domenowy do skonwertowania.</param>
	/// <returns>Model indeksu Azure AI Search.</returns>
	public static SearchIndexDocument ToIndexDocument(SearchDocument doc) => new()
	{
		Id = doc.Id,
		SourceDocumentId = doc.SourceDocumentId,
		Title = doc.Title,
		Content = doc.Content,
		ContentVector = doc.ContentVector ?? [],
		Category = doc.Category,
		SourceType = doc.SourceType,
		Language = doc.Language,
		Tags = doc.Tags,
		ChunkIndex = doc.ChunkIndex,
		UpdatedAt = new DateTimeOffset(doc.UpdatedAt, TimeSpan.Zero),
		IsActive = doc.IsActive
	};

	/// <summary>
	/// Konwertuje model indeksu Azure AI Search na model domenowy,
	/// opcjonalnie wzbogacając go o wynik trafności wyszukiwania.
	/// </summary>
	/// <param name="doc">Model indeksu zwrócony przez Azure AI Search.</param>
	/// <param name="score">Opcjonalny hybrydowy wynik trafności (Reciprocal Rank Fusion).</param>
	/// <returns>Model domenowy dokumentu wyszukiwania.</returns>
	public static SearchDocument FromIndexDocument(SearchIndexDocument doc, double? score = null) => new()
	{
		Id = doc.Id,
		SourceDocumentId = doc.SourceDocumentId,
		Title = doc.Title,
		Content = doc.Content,
		ContentVector = doc.ContentVector?.ToArray(),
		Category = doc.Category,
		SourceType = doc.SourceType,
		Language = doc.Language,
		Tags = doc.Tags,
		ChunkIndex = doc.ChunkIndex,
		UpdatedAt = doc.UpdatedAt.UtcDateTime,
		IsActive = doc.IsActive,
		Score = score
	};
}
