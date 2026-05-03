using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("DataSourceId", "ExternalId", Name = "IX_SourceDocuments_DataSourceId_ExternalId")]
[Index("DataSourceId", "Status", Name = "IX_SourceDocuments_DataSourceId_Status")]
[Index("DataSourceId", "ExternalId", Name = "UQ_SourceDocuments_DataSourceId_ExternalId", IsUnique = true)]
public partial class SourceDocument
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int DataSourceId { get; set; }

	[StringLength(500)]
	public string ExternalId { get; set; } = null!;

	[StringLength(500)]
	public string Title { get; set; } = null!;

	[StringLength(64)]
	public string? ContentHash { get; set; }

	public int Status { get; set; }

	[StringLength(10)]
	public string? Language { get; set; }

	[StringLength(100)]
	public string? Category { get; set; }

	[StringLength(500)]
	public string? Tags { get; set; }

	public int ChunkCount { get; set; }

	public DateTime? LastIndexedAt { get; set; }

	public bool IsActive { get; set; }

	public bool IsDeleted { get; set; }

	public int? UploadedByUserId { get; set; }

	[ForeignKey("DataSourceId")]
	[InverseProperty("SourceDocuments")]
	public virtual DataSource DataSource { get; set; } = null!;

	[InverseProperty("SourceDocument")]
	public virtual ICollection<DocumentUpload> DocumentUploads { get; set; } = new List<DocumentUpload>();

	[InverseProperty("SourceDocument")]
	public virtual ICollection<ImportJobItem> ImportJobItems { get; set; } = new List<ImportJobItem>();

	[InverseProperty("SourceDocument")]
	public virtual ICollection<MessageSource> MessageSources { get; set; } = new List<MessageSource>();

	[ForeignKey("UploadedByUserId")]
	[InverseProperty("SourceDocuments")]
	public virtual User? UploadedByUser { get; set; }
}
