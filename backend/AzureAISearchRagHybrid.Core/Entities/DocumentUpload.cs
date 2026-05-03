using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Status", "CreatedAt", Name = "IX_DocumentUploads_Status_CreatedAt", IsDescending = new[] { false, true })]
[Index("UploadedByUserId", "Status", Name = "IX_DocumentUploads_UploadedByUserId_Status")]
public partial class DocumentUpload
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int UploadedByUserId { get; set; }

	[StringLength(500)]
	public string FileName { get; set; } = null!;

	public int FileSizeBytes { get; set; }

	[StringLength(100)]
	public string ContentType { get; set; } = null!;

	public string RawContent { get; set; } = null!;

	public int Status { get; set; }

	[StringLength(1000)]
	public string? RejectionReason { get; set; }

	public int? ReviewedByUserId { get; set; }

	public DateTime? ReviewedAt { get; set; }

	public int? SourceDocumentId { get; set; }

	[ForeignKey("ReviewedByUserId")]
	[InverseProperty("DocumentUploadReviewedByUsers")]
	public virtual User? ReviewedByUser { get; set; }

	[ForeignKey("SourceDocumentId")]
	[InverseProperty("DocumentUploads")]
	public virtual SourceDocument? SourceDocument { get; set; }

	[ForeignKey("UploadedByUserId")]
	[InverseProperty("DocumentUploadUploadedByUsers")]
	public virtual User UploadedByUser { get; set; } = null!;
}
