using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Enums;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;

public sealed record GetImportJobsQuery : IRequest<Result<PagedResult<ImportJobDto>>>
{
	public int Page { get; init; } = 1;
	public int PageSize { get; init; } = 20;
	public ImportJobStatus? Status { get; init; } = null;
	public int? DataSourceId { get; init; } = null;
}
