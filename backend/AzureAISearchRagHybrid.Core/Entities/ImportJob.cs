using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("DataSourceId", "Status", "CreatedAt", Name = "IX_ImportJobs_DataSourceId_Status_CreatedAt", IsDescending = new[] { false, false, true })]
[Index("Status", "CreatedAt", Name = "IX_ImportJobs_Status_CreatedAt")]
public partial class ImportJob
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

	public int Status { get; set; }

	public int TotalItems { get; set; }

	public int ProcessedItems { get; set; }

	public int FailedItems { get; set; }

	public DateTime? StartedAt { get; set; }

	public DateTime? CompletedAt { get; set; }

	public string? ErrorMessage { get; set; }

	[ForeignKey("DataSourceId")]
	[InverseProperty("ImportJobs")]
	public virtual DataSource DataSource { get; set; } = null!;

	[InverseProperty("ImportJob")]
	public virtual ICollection<ImportJobItem> ImportJobItems { get; set; } = new List<ImportJobItem>();
}
