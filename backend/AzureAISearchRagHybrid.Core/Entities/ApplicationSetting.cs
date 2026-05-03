using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Core.Entities;

[Index("Key", Name = "UQ_ApplicationSettings_Key", IsUnique = true)]
public partial class ApplicationSetting
{
	[Key]
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; }

	[StringLength(256)]
	public string CreatedBy { get; set; } = null!;

	public DateTime? ModifiedAt { get; set; }

	[StringLength(256)]
	public string? ModifiedBy { get; set; }

	[StringLength(100)]
	public string Key { get; set; } = null!;

	[StringLength(500)]
	public string Value { get; set; } = null!;

	[StringLength(50)]
	public string ValueType { get; set; } = null!;

	[StringLength(500)]
	public string? Description { get; set; }
}
