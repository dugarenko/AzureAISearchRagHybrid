using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

public partial class RagSetting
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

	public int ChunkSize { get; set; }

	public int ChunkOverlap { get; set; }

	public int TopK { get; set; }

	[Column(TypeName = "decimal(4, 2)")]
	public decimal Temperature { get; set; }

	public int MaxTokens { get; set; }

	public bool IsDefault { get; set; }

	public int EmbeddingModelId { get; set; }

	public int ChatModelId { get; set; }

	public int SearchIndexId { get; set; }

	[ForeignKey("ChatModelId")]
	[InverseProperty("RagSettingChatModels")]
	public virtual AiModel ChatModel { get; set; } = null!;

	[ForeignKey("EmbeddingModelId")]
	[InverseProperty("RagSettingEmbeddingModels")]
	public virtual AiModel EmbeddingModel { get; set; } = null!;

	[ForeignKey("SearchIndexId")]
	[InverseProperty("RagSettings")]
	public virtual SearchIndex SearchIndex { get; set; } = null!;
}
