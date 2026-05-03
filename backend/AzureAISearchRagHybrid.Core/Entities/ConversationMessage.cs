using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("ConversationId", "CreatedAt", Name = "IX_ConversationMessages_ConversationId_CreatedAt")]
public partial class ConversationMessage
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int ConversationId { get; set; }

	public int Role { get; set; }

	public string Content { get; set; } = null!;

	public int? TokensUsed { get; set; }

	public int? ProcessingTimeMs { get; set; }

	[ForeignKey("ConversationId")]
	[InverseProperty("ConversationMessages")]
	public virtual Conversation Conversation { get; set; } = null!;

	[InverseProperty("ConversationMessage")]
	public virtual ICollection<MessageSource> MessageSources { get; set; } = new List<MessageSource>();
}
