using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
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
/// Obsługuje polecenie <see cref="StartImportJobCommand"/>.
/// Tworzy nowe zadanie importu w statusie Pending.
/// Właściwe przetwarzanie dokumentów wykonywane jest przez tła w warstwie Infrastructure.
/// </summary>
public sealed class StartImportJobCommandHandler
	: IRequestHandler<StartImportJobCommand, Result<ImportJobDto>>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly IImportJobRepository _importJobs;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public StartImportJobCommandHandler(
		IDataSourceRepository dataSources,
		IImportJobRepository importJobs,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_dataSources = dataSources;
		_importJobs = importJobs;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result<ImportJobDto>> Handle(
		StartImportJobCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<ImportJobDto>(Error.Forbidden);
		}

		// 1. Weryfikacja, czy źródło danych istnieje i jest aktywne
		var dataSource = await _dataSources.GetByIdAsync(
			request.DataSourceId, cancellationToken);

		if (dataSource is null || dataSource.IsDeleted)
		{
			return Result.Failure<ImportJobDto>(
				Error.NotFound(nameof(DataSource), request.DataSourceId));
		}

		if (!dataSource.IsActive)
		{
			return Result.Failure<ImportJobDto>(
				new Error(nameof(ErrorMessages.DataSource_Inactive).Replace("_", "."),
					_localizer[nameof(ErrorMessages.DataSource_Inactive), dataSource.Name],
					ErrorType.Conflict));
		}

		// 2. Sprawdzenie, czy nie ma już uruchomionego zadania dla tego źródła danych
		var runningJobs = await _importJobs.GetRunningJobsAsync(cancellationToken);
		var alreadyRunning = runningJobs.Any(j => j.DataSourceId == request.DataSourceId);

		if (alreadyRunning)
		{
			return Result.Failure<ImportJobDto>(
				new Error(nameof(ErrorMessages.ImportJob_AlreadyRunning).Replace("_", "."),
					_localizer[nameof(ErrorMessages.ImportJob_AlreadyRunning), dataSource.Name],
					ErrorType.Conflict));
		}

		// 3. Create a new import job in Pending state
		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var importJob = new ImportJob
		{
			DataSourceId = request.DataSourceId,
			Status = (int)ImportJobStatus.Pending,
			TotalItems = 0,
			ProcessedItems = 0,
			FailedItems = 0,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		// 4. Persist
		var created = await _importJobs.AddAsync(importJob, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		// Attach the navigation so the DTO can include the DataSource name
		created.DataSource = dataSource;

		// 5. Return the DTO (actual execution is triggered by Infrastructure)
		return Result.Success(created.ToDto());
	}
}
