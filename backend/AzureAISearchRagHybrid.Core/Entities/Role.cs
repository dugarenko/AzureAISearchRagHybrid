using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Name", Name = "UQ_Roles_Name", IsUnique = true)]
public partial class Role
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

	[StringLength(200)]
	public string? Description { get; set; }

	[InverseProperty("Role")]
	public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
