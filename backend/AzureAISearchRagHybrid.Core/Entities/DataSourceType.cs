using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Name", Name = "UQ_DataSourceTypes_Name", IsUnique = true)]
public partial class DataSourceType
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(50)]
	public string Name { get; set; } = null!;

	[StringLength(100)]
	public string DisplayName { get; set; } = null!;

	[StringLength(500)]
	public string? Description { get; set; }

	public bool IsActive { get; set; }

	public int SortOrder { get; set; }

	[InverseProperty("DataSourceType")]
	public virtual ICollection<DataSource> DataSources { get; set; } = new List<DataSource>();
}
