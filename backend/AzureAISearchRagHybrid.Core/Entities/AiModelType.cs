using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Name", Name = "UQ_AiModelTypes_Name", IsUnique = true)]
public partial class AiModelType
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

	[InverseProperty("Type")]
	public virtual ICollection<AiModel> AiModels { get; set; } = new List<AiModel>();
}
