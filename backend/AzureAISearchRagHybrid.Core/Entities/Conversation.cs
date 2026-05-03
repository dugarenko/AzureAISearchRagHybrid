using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("UserId", "IsDeleted", "CreatedAt", Name = "IX_Conversations_UserId_IsDeleted_CreatedAt", IsDescending = new[] { false, false, true })]
public partial class Conversation
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int UserId { get; set; }

	[StringLength(200)]
	public string Title { get; set; } = null!;

	[StringLength(100)]
	public string? ModelName { get; set; }

	public string? SystemPromptOverride { get; set; }

	public bool IsDeleted { get; set; }

	[InverseProperty("Conversation")]
	public virtual ICollection<ConversationMessage> ConversationMessages { get; set; } = new List<ConversationMessage>();

	[ForeignKey("UserId")]
	[InverseProperty("Conversations")]
	public virtual User User { get; set; } = null!;
}
