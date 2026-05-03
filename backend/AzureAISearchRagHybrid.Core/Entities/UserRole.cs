using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[PrimaryKey("UserId", "RoleId")]
public partial class UserRole
{
	[Key]
	public int UserId { get; set; }

	[Key]
	public int RoleId { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	[ForeignKey("RoleId")]
	[InverseProperty("UserRoles")]
	public virtual Role Role { get; set; } = null!;

	[ForeignKey("UserId")]
	[InverseProperty("UserRoles")]
	public virtual User User { get; set; } = null!;
}
