using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Core.Entities;

[Keyless]
public partial class VactiveConversation
{
	public int ConversationId { get; set; }

	public int UserId { get; set; }

	[StringLength(256)]
	public string UserEmail { get; set; } = null!;

	[StringLength(201)]
	public string UserFullName { get; set; } = null!;

	[StringLength(200)]
	public string Title { get; set; } = null!;

	[StringLength(100)]
	public string? ModelName { get; set; }

	public int MessageCount { get; set; }

	public int? LastMessageRole { get; set; }

	[StringLength(9)]
	public string LastMessageRoleLabel { get; set; } = null!;

	public string? LastMessageContent { get; set; }

	public DateTime? LastMessageAt { get; set; }

	public DateTime ConversationCreatedAt { get; set; }

	public DateTime? ConversationModifiedAt { get; set; }
}
