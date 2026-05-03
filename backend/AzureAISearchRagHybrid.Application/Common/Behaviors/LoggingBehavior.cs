using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace AzureAISearchRagHybrid.Application.Common.Behaviors;

/// <summary>
/// Zachowanie potoku MediatR logujące nazwę żądania, czas wykonania i status wyniku.
/// Wrażliwe właściwości (Password, Token, ApiKey, Secret) są maskowane.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private static readonly HashSet<string> SensitiveProperties = new(StringComparer.OrdinalIgnoreCase)
	{
		"Password",
		"PasswordHash",
		"Token",
		"AccessToken",
		"RefreshToken",
		"ApiKey",
		"Secret",
		"ConnectionString",
		"ClientSecret"
	};

	private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
	private readonly ILogLocalizationService _logLocalization;

	public LoggingBehavior(
		ILogger<LoggingBehavior<TRequest, TResponse>> logger,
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
		var requestName = typeof(TRequest).Name;

		var localizer = await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken);

		_logger.LogInformation(
			localizer[nameof(LogMessages.Log_HandlingRequest)],
			requestName,
			SerializeMasked(request));

		var stopwatch = Stopwatch.StartNew();

		TResponse response;
		bool success;

		try
		{
			response = await next();
			success = IsSuccessResult(response);
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			_logger.LogError(
				ex,
				localizer[nameof(LogMessages.Log_RequestFailed)],
				requestName,
				stopwatch.ElapsedMilliseconds);
			throw;
		}

		stopwatch.Stop();

		if (success)
		{
			_logger.LogInformation(
				localizer[nameof(LogMessages.Log_RequestSucceeded)],
				requestName,
				stopwatch.ElapsedMilliseconds);
		}
		else
		{
			_logger.LogWarning(
				localizer[nameof(LogMessages.Log_RequestWithFailure)],
				requestName,
				stopwatch.ElapsedMilliseconds);
		}

		return response;
	}

	private static bool IsSuccessResult(TResponse response)
	{
		if (response is null)
			return false;

		var type = response.GetType();
		var isSuccessProp = type.GetProperty("IsSuccess");

		if (isSuccessProp is not null && isSuccessProp.PropertyType == typeof(bool))
			return (bool)isSuccessProp.GetValue(response)!;

		return true;
	}

	private static string SerializeMasked(TRequest request)
	{
		try
		{
			var dict = new Dictionary<string, object?>();

			foreach (var prop in typeof(TRequest).GetProperties())
			{
				var value = SensitiveProperties.Contains(prop.Name)
					? "***"
					: prop.GetValue(request);

				dict[prop.Name] = value;
			}

			return JsonSerializer.Serialize(dict);
		}
		catch
		{
			return typeof(TRequest).Name;
		}
	}
}
