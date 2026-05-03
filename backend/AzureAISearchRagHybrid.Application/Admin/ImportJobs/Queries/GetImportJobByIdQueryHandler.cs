using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetImportJobByIdQuery"/>.
/// Zwraca zadanie importu wraz ze wszystkimi jego elementami. Wymaga roli Admin.
/// </summary>
public sealed class GetImportJobByIdQueryHandler
	: IRequestHandler<GetImportJobByIdQuery, Result<ImportJobDto>>
{
	private readonly IImportJobRepository _importJobs;
	private readonly ICurrentUserService _currentUser;

	public GetImportJobByIdQueryHandler(
		IImportJobRepository importJobs,
		ICurrentUserService currentUser)
	{
		_importJobs = importJobs;
		_currentUser = currentUser;
	}

	public async Task<Result<ImportJobDto>> Handle(
		GetImportJobByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<ImportJobDto>(Error.Forbidden);

		var job = await _importJobs.GetWithItemsAsync(request.JobId, cancellationToken);

		if (job is null)
			return Result.Failure<ImportJobDto>(Error.NotFound(nameof(ImportJob), request.JobId));

		return Result.Success(job.ToDto());
	}
}
