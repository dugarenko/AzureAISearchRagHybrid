using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetImportJobsQuery"/>.
/// Zwraca stronicowaną listę zadań importu z opcjonalnym filtrowaniem. Wymaga roli Admin.
/// </summary>
public sealed class GetImportJobsQueryHandler
	: IRequestHandler<GetImportJobsQuery, Result<PagedResult<ImportJobDto>>>
{
	private readonly IImportJobRepository _importJobs;
	private readonly ICurrentUserService _currentUser;

	public GetImportJobsQueryHandler(
		IImportJobRepository importJobs,
		ICurrentUserService currentUser)
	{
		_importJobs = importJobs;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<ImportJobDto>>> Handle(
		GetImportJobsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<PagedResult<ImportJobDto>>(Error.Forbidden);

		PagedResult<Core.Entities.ImportJob> paged;

		if (request.DataSourceId.HasValue)
		{
			paged = await _importJobs.GetByDataSourceIdAsync(
				request.DataSourceId.Value,
				request.Page,
				request.PageSize,
				cancellationToken);
		}
		else if (request.Status.HasValue)
		{
			paged = await _importJobs.GetByStatusAsync(
				request.Status.Value,
				request.Page,
				request.PageSize,
				cancellationToken);
		}
		else
		{
			paged = await _importJobs.GetAllAsync(
				request.Page,
				request.PageSize,
				cancellationToken);
		}

		var mapped = paged.Map(x => x.ToDto());

		return Result.Success(mapped);
	}
}
