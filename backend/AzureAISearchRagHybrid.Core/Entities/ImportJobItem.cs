using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("ImportJobId", "Status", Name = "IX_ImportJobItems_ImportJobId_Status")]
public partial class ImportJobItem
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int ImportJobId { get; set; }

	public int? SourceDocumentId { get; set; }

	[StringLength(500)]
	public string ExternalId { get; set; } = null!;

	public int Status { get; set; }

	public string? ErrorMessage { get; set; }

	public int? ProcessingTimeMs { get; set; }

	[ForeignKey("ImportJobId")]
	[InverseProperty("ImportJobItems")]
	public virtual ImportJob ImportJob { get; set; } = null!;

	[ForeignKey("SourceDocumentId")]
	[InverseProperty("ImportJobItems")]
	public virtual SourceDocument? SourceDocument { get; set; }
}
