using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("UserId", Name = "UQ_UserSettings_UserId", IsUnique = true)]
public partial class UserSetting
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
	public string? DefaultConversationTitle { get; set; }

	public int MaxMessagesInView { get; set; }

	[ForeignKey("UserId")]
	[InverseProperty("UserSetting")]
	public virtual User User { get; set; } = null!;
}
