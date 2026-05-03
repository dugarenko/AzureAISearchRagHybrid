using Azure.Search.Documents.Indexes;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace AzureAISearchRagHybrid.Infrastructure.Diagnostics;

/// <summary>
/// Serwis diagnostyki systemu, sprawdzający stan zdrowia (health) komponentów:
/// bazy danych, usługi Azure AI Search oraz Azure OpenAI.
/// </summary>
public class DiagnosticsService : IDiagnosticsService
{
	private readonly AppDbContext _context;
	private readonly SearchIndexClient _searchIndexClient;
	private readonly IEmbeddingService _embeddingService;
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ILogger<DiagnosticsService> _logger;
	private readonly IStringLocalizer<ErrorMessages> _errLocalizer;
	private readonly IStringLocalizer<ApiMessages> _apiLocalizer;
	private readonly ILogLocalizationService _logLocalization;

	public DiagnosticsService(
		AppDbContext context,
		SearchIndexClient searchIndexClient,
		IEmbeddingService embeddingService,
		IRagSettingsRepository ragSettings,
		ILogger<DiagnosticsService> logger,
		IStringLocalizer<ErrorMessages> errLocalizer,
		IStringLocalizer<ApiMessages> apiLocalizer,
		ILogLocalizationService logLocalization)
	{
		_context = context;
		_searchIndexClient = searchIndexClient;
		_embeddingService = embeddingService;
		_ragSettings = ragSettings;
		_logger = logger;
		_errLocalizer = errLocalizer;
		_apiLocalizer = apiLocalizer;
		_logLocalization = logLocalization;
	}

	/// <summary>
	/// Sprawdza stan zdrowia wszystkich komponentów systemu i zwraca zbiorczy wynik diagnostyki.
	/// Komponenty są sprawdzane sekwencyjnie ze względu na współdzielony DbContext w scope.
	/// </summary>
	public async Task<Result<DiagnosticsResult>> GetDiagnosticsAsync(CancellationToken cancellationToken = default)
	{
		try
		{
			// Sekwencyjne sprawdzanie komponentów — współdzielony DbContext w scope
			// nie obsługuje równoległych operacji (Task.WhenAll powoduje błąd współbieżności).
			var componentResults = new[]
			{
				await CheckDatabaseAsync(cancellationToken),
				await CheckSearchServiceAsync(cancellationToken),
				await CheckOpenAiServiceAsync(cancellationToken)
			};

			var components = componentResults
				.Where(r => r.IsSuccess)
				.Select(r => r.Value)
				.ToList();

			var overallStatus = components.All(c => c.Status == ComponentStatus.Healthy)
				? SystemHealthStatus.Healthy
				: components.Any(c => c.Status == ComponentStatus.Unhealthy)
					? SystemHealthStatus.Unhealthy
					: SystemHealthStatus.Degraded;

			return Result<DiagnosticsResult>.Success(new DiagnosticsResult
			{
				OverallStatus = overallStatus,
				Components = components.AsReadOnly(),
				CheckedAt = DateTime.UtcNow
			});
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Diagnostics_CheckFailed)]);
			return Result.Failure<DiagnosticsResult>(
				Error.ExternalServiceError("Diagnostics", ex.Message));
		}
	}

	/// <summary>Sprawdza dostępność bazy danych i mierzy czas odpowiedzi.</summary>
	public async Task<Result<ComponentHealth>> CheckDatabaseAsync(CancellationToken cancellationToken = default)
	{
		var sw = Stopwatch.StartNew();
		try
		{
			var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
			sw.Stop();

			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "Database",
				Status = canConnect ? ComponentStatus.Healthy : ComponentStatus.Unhealthy,
				Message = canConnect
					? _apiLocalizer[nameof(ApiMessages.Diagnostics_DatabaseConnected)]
					: _apiLocalizer[nameof(ApiMessages.Diagnostics_DatabaseConnectFailed)],
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
		catch (Exception ex)
		{
			sw.Stop();
			_logger.LogWarning(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Diagnostics_DatabaseCheckFailed)]);
			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "Database",
				Status = ComponentStatus.Unhealthy,
				Message = ex.Message,
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
	}

	/// <summary>Sprawdza dostępność usługi Azure AI Search poprzez pobranie domyślnego indeksu.</summary>
	public async Task<Result<ComponentHealth>> CheckSearchServiceAsync(CancellationToken cancellationToken = default)
	{
		var sw = Stopwatch.StartNew();
		try
		{
			var settings = await _ragSettings.GetDefaultAsync(cancellationToken);
			var indexName = settings?.SearchIndex?.Name
				?? throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.RagSettings_SearchIndexNotConfigured)]);

			await _searchIndexClient.GetIndexAsync(indexName, cancellationToken);
			sw.Stop();

			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "AzureAISearch",
				Status = ComponentStatus.Healthy,
				Message = _apiLocalizer[nameof(ApiMessages.Diagnostics_IndexAccessible), indexName],
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
		catch (Exception ex)
		{
			sw.Stop();
			_logger.LogWarning(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Diagnostics_SearchCheckFailed)]);
			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "AzureAISearch",
				Status = ComponentStatus.Unhealthy,
				Message = ex.Message,
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
	}

	/// <summary>Sprawdza dostępność Azure OpenAI poprzez wygenerowanie testowego embeddingu dla tekstu <c>health check</c>.</summary>
	public async Task<Result<ComponentHealth>> CheckOpenAiServiceAsync(CancellationToken cancellationToken = default)
	{
		var sw = Stopwatch.StartNew();
		try
		{
			var settings = await _ragSettings.GetDefaultAsync(cancellationToken);
			var deploymentName = settings?.EmbeddingModel?.Name ?? string.Empty;

			// Test with a minimal embedding call
			var result = await _embeddingService.GenerateEmbeddingAsync("health check", deploymentName, cancellationToken);
			sw.Stop();

			if (result.IsSuccess)
			{
				return Result<ComponentHealth>.Success(new ComponentHealth
				{
					Name = "AzureOpenAI",
					Status = ComponentStatus.Healthy,
					Message = _apiLocalizer[nameof(ApiMessages.Diagnostics_EmbeddingResponsive), deploymentName],
					LatencyMs = sw.Elapsed.TotalMilliseconds,
					CheckedAt = DateTime.UtcNow
				});
			}

			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "AzureOpenAI",
				Status = ComponentStatus.Unhealthy,
				Message = result.Error.Message,
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
		catch (Exception ex)
		{
			sw.Stop();
			_logger.LogWarning(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Diagnostics_OpenAiCheckFailed)]);
			return Result<ComponentHealth>.Success(new ComponentHealth
			{
				Name = "AzureOpenAI",
				Status = ComponentStatus.Unhealthy,
				Message = ex.Message,
				LatencyMs = sw.Elapsed.TotalMilliseconds,
				CheckedAt = DateTime.UtcNow
			});
		}
	}
}
