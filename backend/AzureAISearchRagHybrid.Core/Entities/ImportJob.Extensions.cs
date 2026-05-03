using AzureAISearchRagHybrid.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace AzureAISearchRagHybrid.Core.Entities;

public partial class ImportJob
{
	[NotMapped]
	public bool IsCompleted =>
		Status == (int)ImportJobStatus.Completed
		|| Status == (int)ImportJobStatus.Failed
		|| Status == (int)ImportJobStatus.PartiallyCompleted
		|| Status == (int)ImportJobStatus.Cancelled;

	[NotMapped]
	public int SkippedItems => TotalItems - ProcessedItems - FailedItems;
}
