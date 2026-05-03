using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Keyless]
public partial class VimportJobsSummary
{
	public int ImportJobId { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public int DataSourceId { get; set; }

	[StringLength(200)]
	public string DataSourceName { get; set; } = null!;

	public int DataSourceType { get; set; }

	[StringLength(100)]
	public string DataSourceTypeLabel { get; set; } = null!;

	public int Status { get; set; }

	[StringLength(18)]
	public string StatusLabel { get; set; } = null!;

	public int TotalItems { get; set; }

	public int ProcessedItems { get; set; }

	public int FailedItems { get; set; }

	public int? PendingItems { get; set; }

	[Column(TypeName = "decimal(5, 2)")]
	public decimal? ProgressPct { get; set; }

	public DateTime? StartedAt { get; set; }

	public DateTime? CompletedAt { get; set; }

	public int? DurationSeconds { get; set; }

	public string? ErrorMessage { get; set; }
}
