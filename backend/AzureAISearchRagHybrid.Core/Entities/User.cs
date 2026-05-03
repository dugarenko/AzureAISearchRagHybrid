using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Email", Name = "UQ_Users_Email", IsUnique = true)]
public partial class User
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(256)]
	public string Email { get; set; } = null!;

	[StringLength(512)]
	public string PasswordHash { get; set; } = null!;

	[StringLength(100)]
	public string FirstName { get; set; } = null!;

	[StringLength(100)]
	public string LastName { get; set; } = null!;

	public bool IsActive { get; set; }

	public bool IsDeleted { get; set; }

	public bool IsBlocked { get; set; }

	[StringLength(128)]
	public string? ActivationToken { get; set; }

	public DateTime? ActivationTokenExpiresAt { get; set; }

	[InverseProperty("User")]
	public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

	[InverseProperty("ReviewedByUser")]
	public virtual ICollection<DocumentUpload> DocumentUploadReviewedByUsers { get; set; } = new List<DocumentUpload>();

	[InverseProperty("UploadedByUser")]
	public virtual ICollection<DocumentUpload> DocumentUploadUploadedByUsers { get; set; } = new List<DocumentUpload>();

	[InverseProperty("User")]
	public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

	[InverseProperty("User")]
	public virtual ICollection<SecurityIncident> SecurityIncidents { get; set; } = new List<SecurityIncident>();

	[InverseProperty("UploadedByUser")]
	public virtual ICollection<SourceDocument> SourceDocuments { get; set; } = new List<SourceDocument>();

	[InverseProperty("User")]
	public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

	[InverseProperty("User")]
	public virtual UserSetting? UserSetting { get; set; }
}
