using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("ConversationMessageId", Name = "IX_MessageSources_ConversationMessageId")]
public partial class MessageSource
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	public int ConversationMessageId { get; set; }

	public int? SourceDocumentId { get; set; }

	[StringLength(500)]
	public string Title { get; set; } = null!;

	[StringLength(2000)]
	public string? Excerpt { get; set; }

	[Column(TypeName = "decimal(10, 6)")]
	public decimal Score { get; set; }

	[StringLength(50)]
	public string? SourceType { get; set; }

	[ForeignKey("ConversationMessageId")]
	[InverseProperty("MessageSources")]
	public virtual ConversationMessage ConversationMessage { get; set; } = null!;

	[ForeignKey("SourceDocumentId")]
	[InverseProperty("MessageSources")]
	public virtual SourceDocument? SourceDocument { get; set; }
}
