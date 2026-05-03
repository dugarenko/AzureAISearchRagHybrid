using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace AzureAISearchRagHybrid.Infrastructure.Import;

/// <summary>
/// Serwis tła odpytujący bazę danych w poszukiwaniu zadań importu ze statusem Pending
/// i uruchamiający je za pośrednictwem <see cref="ImportOrchestrator"/>.
/// Zadania są przetwarzane sekwencyjnie (jedno na raz) co 5 sekund, aby nie przeciążać
/// limitów szybkości Azure OpenAI Embeddings API.
/// </summary>
public class ImportJobBackgroundService : BackgroundService
{
	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<ImportJobBackgroundService> _logger;
	private static readonly TimeSpan _pollInterval = TimeSpan.FromSeconds(5);

	public ImportJobBackgroundService(
		IServiceScopeFactory scopeFactory,
		ILogger<ImportJobBackgroundService> logger)
	{
		_scopeFactory = scopeFactory;
		_logger = logger;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation((await GetLogLocalizerAsync(stoppingToken))[nameof(LogMessages.ImportBgs_Started)]);

		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				await ProcessPendingJobsAsync(stoppingToken);
			}
			catch (OperationCanceledException)
			{
				// Normal shutdown — exit loop cleanly
				break;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, (await GetLogLocalizerAsync(stoppingToken))[nameof(LogMessages.ImportBgs_UnhandledError)]);
			}

			await Task.Delay(_pollInterval, stoppingToken);
		}

		_logger.LogInformation((await GetLogLocalizerAsync(stoppingToken))[nameof(LogMessages.ImportBgs_Stopped)]);
	}

	private async Task ProcessPendingJobsAsync(CancellationToken cancellationToken)
	{
		// Each iteration creates its own scope so Scoped services (DbContext, repositories) are fresh
		using var scope = _scopeFactory.CreateScope();
		var importJobRepo = scope.ServiceProvider.GetRequiredService<IImportJobRepository>();
		var importer = scope.ServiceProvider.GetRequiredService<IDocumentImporter>();
		var logLocalizer = await ResolveLogLocalizerAsync(scope, cancellationToken);

		var pendingJobs = await importJobRepo.GetPendingJobsAsync(cancellationToken);

		if (pendingJobs.Count == 0)
			return;

		_logger.LogInformation(logLocalizer[nameof(LogMessages.ImportBgs_FoundPendingJobs)], pendingJobs.Count);

		foreach (var job in pendingJobs)
		{
			if (cancellationToken.IsCancellationRequested)
				break;

			_logger.LogInformation(logLocalizer[nameof(LogMessages.ImportBgs_StartingJob)], job.Id, job.DataSourceId);

			var result = await importer.ImportAsync(job.DataSourceId, existingJobId: job.Id, cancellationToken: cancellationToken);

			if (result.IsFailure)
				_logger.LogError(logLocalizer[nameof(LogMessages.Import_BackgroundJobFailed)], job.Id, result.Error.Message);
			else
				_logger.LogInformation(logLocalizer[nameof(LogMessages.Import_BackgroundJobFinished)], job.Id, result.Value.Status);
		}
	}

	private async Task<IStringLocalizer> GetLogLocalizerAsync(CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();
		return await ResolveLogLocalizerAsync(scope, cancellationToken);
	}

	private static async Task<IStringLocalizer> ResolveLogLocalizerAsync(IServiceScope scope, CancellationToken cancellationToken)
	{
		var logLocalization = scope.ServiceProvider.GetRequiredService<ILogLocalizationService>();
		return await LogMessages.ResourceManager.ForCulture(logLocalization, cancellationToken);
	}
}
