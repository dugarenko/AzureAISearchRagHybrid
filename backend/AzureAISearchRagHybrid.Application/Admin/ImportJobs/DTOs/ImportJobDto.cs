using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;

/// <summary>
/// DTO zadania importu danych wraz ze statystykami postępu.
/// </summary>
public sealed class ImportJobDto
{
	public int Id { get; set; }
	public int DataSourceId { get; set; }
	public string? DataSourceName { get; set; }
	public ImportJobStatus Status { get; set; }
	public int TotalItems { get; set; }
	public int ProcessedItems { get; set; }
	public int FailedItems { get; set; }
	public int SkippedItems { get; set; }
	public int ProgressPercent { get; set; }
	public DateTime? StartedAt { get; set; }
	public DateTime? CompletedAt { get; set; }
	public string? ErrorMessage { get; set; }
	public DateTime CreatedAt { get; set; }
	public bool IsCompleted { get; set; }
	public List<ImportJobItemDto> Items { get; set; } = [];
}
