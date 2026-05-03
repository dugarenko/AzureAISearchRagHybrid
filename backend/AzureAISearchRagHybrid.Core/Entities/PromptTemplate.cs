using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Core.Entities;

public partial class PromptTemplate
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

	public string SystemPrompt { get; set; } = null!;

	public string ContextTemplate { get; set; } = null!;

	public bool IsDefault { get; set; }

	public bool IsActive { get; set; }
}
