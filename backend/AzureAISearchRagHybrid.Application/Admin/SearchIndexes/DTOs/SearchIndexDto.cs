namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;

/// <summary>
/// DTO indeksu wyszukiwania Azure AI Search.
/// </summary>
public record SearchIndexDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public bool IsActive { get; init; }
	public int SortOrder { get; init; }
	public string IndexSchema { get; init; } = "{}";
	public DateTime CreatedAt { get; init; }
	public DateTime? ModifiedAt { get; init; }
}
