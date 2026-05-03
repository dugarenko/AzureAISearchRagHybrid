using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("TypeId", "IsActive", Name = "IX_AiModels_TypeId_IsActive")]
[Index("Name", "TypeId", Name = "UQ_AiModels_Name_TypeId", IsUnique = true)]
public partial class AiModel
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(100)]
	public string Name { get; set; } = null!;

	public bool IsActive { get; set; }

	public int SortOrder { get; set; }

	public int TypeId { get; set; }

	[InverseProperty("ChatModel")]
	public virtual ICollection<RagSetting> RagSettingChatModels { get; set; } = new List<RagSetting>();

	[InverseProperty("EmbeddingModel")]
	public virtual ICollection<RagSetting> RagSettingEmbeddingModels { get; set; } = new List<RagSetting>();

	[ForeignKey("TypeId")]
	[InverseProperty("AiModels")]
	public virtual AiModelType Type { get; set; } = null!;
}
