using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Name", Name = "UQ_SearchIndexes_Name", IsUnique = true)]
public partial class SearchIndex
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

	public bool IsActive { get; set; }

	public int SortOrder { get; set; }

	public string IndexSchema { get; set; } = null!;

	[InverseProperty("SearchIndex")]
	public virtual ICollection<RagSetting> RagSettings { get; set; } = new List<RagSetting>();
}
