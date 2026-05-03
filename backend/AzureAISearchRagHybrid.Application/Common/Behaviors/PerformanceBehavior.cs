using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace AzureAISearchRagHybrid.Application.Common.Behaviors;

/// <summary>
/// Zachowanie potoku MediatR rejestrujące ostrzeżenie, gdy żądanie trwa dłużej niż 500 ms.
/// </summary>
public sealed class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private const int WarningThresholdMs = 500;

	private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
	private readonly ILogLocalizationService _logLocalization;

	public PerformanceBehavior(
		ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
		ILogLocalizationService logLocalization)
	{
		_logger = logger;
		_logLocalization = logLocalization;
	}

	public async Task<TResponse> Handle(
		TRequest request,
		RequestHandlerDelegate<TResponse> next,
		CancellationToken cancellationToken)
	{
		var stopwatch = Stopwatch.StartNew();

		var response = await next();

		stopwatch.Stop();

		var elapsedMs = stopwatch.ElapsedMilliseconds;

		if (elapsedMs > WarningThresholdMs)
		{
			var localizer = await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken);
			_logger.LogWarning(
				localizer[nameof(LogMessages.Log_LongRunningRequest)],
				typeof(TRequest).Name,
				elapsedMs,
				WarningThresholdMs,
				request);
		}

		return response;
	}
}
