namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;

/// <summary>
/// Skrócone DTO dokumentu w kolejce recenzji (bez surowej treści).
/// </summary>
public class DocumentReviewSummaryDto
{
	public int Id { get; set; }
	public string FileName { get; set; } = string.Empty;
	public int FileSizeBytes { get; set; }
	public string ContentType { get; set; } = string.Empty;
	public int StatusCode { get; set; }
	public string Status { get; set; } = string.Empty;
	public int UploadedByUserId { get; set; }
	public string UploadedByEmail { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; }
}

public class DocumentReviewDetailDto : DocumentReviewSummaryDto
{
	public string RawContent { get; set; } = string.Empty;
	public string? RejectionReason { get; set; }
	public int? ReviewedByUserId { get; set; }
	public string? ReviewedByEmail { get; set; }
	public DateTime? ReviewedAt { get; set; }
	public int? SourceDocumentId { get; set; }
}
