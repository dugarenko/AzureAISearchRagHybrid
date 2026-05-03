namespace AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;

/// <summary>
/// DTO źródła danych wraz z informacjami o jego typie i liczbie dokumentów.
/// </summary>
public sealed class DataSourceDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? Description { get; set; }
	public int DataSourceTypeId { get; set; }
	public string DataSourceTypeName { get; set; } = string.Empty;
	public string DataSourceTypeDisplayName { get; set; } = string.Empty;
	public bool IsActive { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? ModifiedAt { get; set; }
	public int DocumentCount { get; set; }
}
