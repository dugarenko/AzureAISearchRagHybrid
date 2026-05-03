using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;

/// <summary>
/// DTO pojedynczego elementu zadania importu.
/// </summary>
public sealed class ImportJobItemDto
{
	public int Id { get; set; }
	public string ExternalId { get; set; } = string.Empty;
	public string? Title { get; set; }
	public ImportJobItemStatus Status { get; set; }
	public string? ErrorMessage { get; set; }
	public int? ProcessingTimeMs { get; set; }
	public int? SourceDocumentId { get; set; }
	public DateTime CreatedAt { get; set; }
}
