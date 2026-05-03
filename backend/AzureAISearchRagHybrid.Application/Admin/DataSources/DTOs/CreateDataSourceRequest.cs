namespace AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;

/// <summary>
/// Dane żądania utworzenia nowego źródła danych przesyłane przez klienta API.
/// </summary>
public sealed class CreateDataSourceRequest
{
	public string Name { get; set; } = string.Empty;
	public string? Description { get; set; }
	public int DataSourceTypeId { get; set; }
	public string? ConnectionString { get; set; }
	public string? Configuration { get; set; }
}
