using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CancelImportJobCommand"/>.
/// Ustawia status zadania na anulowane, o ile nie zostało już zakończone. Wymaga roli Admin.
/// </summary>
public sealed class CancelImportJobCommandHandler
	: IRequestHandler<CancelImportJobCommand, Result>
{
	private readonly IImportJobRepository _importJobs;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public CancelImportJobCommandHandler(
		IImportJobRepository importJobs,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_importJobs = importJobs;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(
		CancelImportJobCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var job = await _importJobs.GetByIdAsync(request.JobId, cancellationToken);

		if (job is null)
		{
			return Result.Failure(Error.NotFound(nameof(ImportJob), request.JobId));
		}

		if (job.IsCompleted)
		{
			return Result.Failure(new Error(
				"ImportJob.AlreadyCompleted",
				_localizer[nameof(ErrorMessages.ImportJob_AlreadyCompleted), request.JobId, job.Status],
				ErrorType.Conflict));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		job.Status = (int)ImportJobStatus.Cancelled;
		job.CompletedAt = now;
		job.ModifiedAt = now;
		job.ModifiedBy = userEmail;

		await _importJobs.UpdateAsync(job, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
