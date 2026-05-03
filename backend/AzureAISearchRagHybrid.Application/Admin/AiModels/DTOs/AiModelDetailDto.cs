namespace AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;

/// <summary>
/// Szczegółowe DTO modelu AI – używane na stronach CRUD w panelu administracyjnym.
/// </summary>
public record AiModelDetailDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public bool IsActive { get; init; }
	public int SortOrder { get; init; }
	public int TypeId { get; init; }
	public string TypeName { get; init; } = string.Empty;
	public DateTime CreatedAt { get; init; }
}
