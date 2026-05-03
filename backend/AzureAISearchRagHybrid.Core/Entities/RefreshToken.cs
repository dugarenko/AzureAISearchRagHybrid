using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("FamilyId", Name = "IX_RefreshTokens_FamilyId")]
[Index("UserId", "ExpiresAt", Name = "IX_RefreshTokens_UserId_ExpiresAt")]
[Index("Token", Name = "UQ_RefreshTokens_Token", IsUnique = true)]
public partial class RefreshToken
{
	[Key]
	public long Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(256)]
	public string Token { get; set; } = null!;

	public Guid FamilyId { get; set; }

	public int UserId { get; set; }

	public DateTime ExpiresAt { get; set; }

	[StringLength(45)]
	public string? IpAddress { get; set; }

	public bool IsRevoked { get; set; }

	public DateTime? RevokedAt { get; set; }

	[StringLength(256)]
	public string? ReplacedByToken { get; set; }

	[ForeignKey("UserId")]
	[InverseProperty("RefreshTokens")]
	public virtual User User { get; set; } = null!;
}
