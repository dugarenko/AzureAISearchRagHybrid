using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

public partial class DataSource
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(200)]
	public string Name { get; set; } = null!;

	[StringLength(1000)]
	public string? Description { get; set; }

	public string? ConnectionStringEncrypted { get; set; }

	public string? Configuration { get; set; }

	public bool IsActive { get; set; }

	public bool IsDeleted { get; set; }

	public int DataSourceTypeId { get; set; }

	[ForeignKey("DataSourceTypeId")]
	[InverseProperty("DataSources")]
	public virtual DataSourceType DataSourceType { get; set; } = null!;

	[InverseProperty("DataSource")]
	public virtual ICollection<ImportJob> ImportJobs { get; set; } = new List<ImportJob>();

	[InverseProperty("DataSource")]
	public virtual ICollection<SourceDocument> SourceDocuments { get; set; } = new List<SourceDocument>();
}
