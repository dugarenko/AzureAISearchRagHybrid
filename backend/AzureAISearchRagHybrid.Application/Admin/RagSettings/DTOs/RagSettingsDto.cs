namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;

/// <summary>
/// DTO konfiguracji RAG zawierające parametry chunków, modeli AI i indeksu wyszukiwania.
/// </summary>
public record RagSettingsDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public int ChunkSize { get; init; }
	public int ChunkOverlap { get; init; }
	public int TopK { get; init; }
	public decimal Temperature { get; init; }
	public int MaxTokens { get; init; }
	public int EmbeddingModelId { get; init; }
	public string EmbeddingModelName { get; init; } = string.Empty;
	public int ChatModelId { get; init; }
	public string ChatModelName { get; init; } = string.Empty;
	public int SearchIndexId { get; init; }
	public string SearchIndexName { get; init; } = string.Empty;
	public bool IsDefault { get; init; }
	public DateTime CreatedAt { get; init; }
	public DateTime? ModifiedAt { get; init; }
}
