using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

public partial class User
{
	[NotMapped]
	public string FullName => $"{FirstName} {LastName}".Trim();
}
