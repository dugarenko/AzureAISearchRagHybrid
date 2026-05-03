using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Status", "DetectedAt", Name = "IX_SecurityIncidents_Status_DetectedAt", IsDescending = new[] { false, true })]
[Index("UserId", Name = "IX_SecurityIncidents_UserId")]
public partial class SecurityIncident
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int Type { get; set; }

	public int Status { get; set; }

	public int UserId { get; set; }

	[StringLength(256)]
	public string UserEmail { get; set; } = null!;

	public DateTime DetectedAt { get; set; }

	[StringLength(45)]
	public string? IpAddress { get; set; }

	public string? Details { get; set; }

	public DateTime? AcknowledgedAt { get; set; }

	[StringLength(256)]
	public string? AcknowledgedBy { get; set; }

	public DateTime? ResolvedAt { get; set; }

	[StringLength(256)]
	public string? ResolvedBy { get; set; }

	[StringLength(1000)]
	public string? ResolutionNote { get; set; }

	[ForeignKey("UserId")]
	[InverseProperty("SecurityIncidents")]
	public virtual User User { get; set; } = null!;
}
