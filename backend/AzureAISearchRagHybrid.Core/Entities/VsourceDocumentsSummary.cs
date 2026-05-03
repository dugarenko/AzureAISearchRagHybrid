using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Core.Entities;

[Keyless]
public partial class VsourceDocumentsSummary
{
	public int SourceDocumentId { get; set; }

	public DateTime CreatedAt { get; set; }

	public DateTime? ModifiedAt { get; set; }

	public int DataSourceId { get; set; }

	[StringLength(200)]
	public string DataSourceName { get; set; } = null!;

	public int DataSourceType { get; set; }

	[StringLength(100)]
	public string DataSourceTypeLabel { get; set; } = null!;

	public bool DataSourceIsActive { get; set; }

	[StringLength(500)]
	public string ExternalId { get; set; } = null!;

	[StringLength(500)]
	public string Title { get; set; } = null!;

	[StringLength(64)]
	public string? ContentHash { get; set; }

	public int Status { get; set; }

	[StringLength(8)]
	public string StatusLabel { get; set; } = null!;

	[StringLength(10)]
	public string? Language { get; set; }

	[StringLength(100)]
	public string? Category { get; set; }

	[StringLength(500)]
	public string? Tags { get; set; }

	public int ChunkCount { get; set; }

	public DateTime? LastIndexedAt { get; set; }

	public bool IsActive { get; set; }
}
