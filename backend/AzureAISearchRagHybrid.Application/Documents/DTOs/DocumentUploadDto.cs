namespace AzureAISearchRagHybrid.Application.Documents.DTOs;

/// <summary>
/// DTO reprezentujące przesłany dokument wraz z jego statusem recenzji.
/// </summary>
public class DocumentUploadDto
{
	public int Id { get; set; }
	public string FileName { get; set; } = string.Empty;
	public int FileSizeBytes { get; set; }
	public string ContentType { get; set; } = string.Empty;
	public int StatusCode { get; set; }
	public string Status { get; set; } = string.Empty;
	public string? RejectionReason { get; set; }
	public int? SourceDocumentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? ReviewedAt { get; set; }
}
