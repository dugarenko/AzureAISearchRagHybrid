using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace AzureAISearchRagHybrid.Api.Middleware;

/// <summary>
/// Middleware do globalnej obsługi nieoczekiwanych wyjątków.
/// Przechwytuje wyjątki rzucone podczas przetwarzania żądania HTTP,
/// loguje je oraz zwraca ustandaryzowaną odpowiedź w formacie <c>application/problem+json</c>.
/// </summary>
public class ExceptionMiddleware(
	RequestDelegate next,
	ILogger<ExceptionMiddleware> logger,
	IStringLocalizer<SharedResources> localizer)
{
	/// <summary>
	/// Przetwarza żądanie HTTP i przechwytuje wszelkie nieobsłużone wyjątki.
	/// </summary>
	/// <param name="context">Kontekst bieżącego żądania HTTP.</param>
	/// <param name="logLocalization">Serwis lokalizacji komunikatów logowania.</param>
	public async Task InvokeAsync(HttpContext context, ILogLocalizationService logLocalization)
	{
		try
		{
			await next(context);
		}
		catch (Exception ex)
		{
			var logLocalizer = await LogMessages.ResourceManager.ForCulture(logLocalization, context.RequestAborted);
			logger.LogError(ex, logLocalizer[nameof(LogMessages.Exception_Unhandled)].Value,
				context.Request.Method, context.Request.Path);

			await HandleExceptionAsync(context, ex);
		}
	}

	/// <summary>
	/// Obsługuje wyjątek poprzez ustawienie odpowiedniego kodu statusu HTTP
	/// i zapisanie szczegółów błędu w odpowiedzi w formacie ProblemDetails.
	/// </summary>
	/// <param name="context">Kontekst bieżącego żądania HTTP.</param>
	/// <param name="exception">Przechwycony wyjątek do obsługi.</param>
	private async Task HandleExceptionAsync(HttpContext context, Exception exception)
	{
		var (status, title, detail) = exception switch
		{
			OperationCanceledException => (499,
				localizer[nameof(SharedResources.Title_RequestCancelled)].Value,
				localizer[nameof(SharedResources.Detail_RequestCancelled)].Value),
			UnauthorizedAccessException => (401,
				localizer[nameof(SharedResources.Title_Unauthorized)].Value,
				localizer[nameof(SharedResources.Detail_AccessDenied)].Value),
			_ => (500,
				localizer[nameof(SharedResources.Title_InternalServerError)].Value,
				localizer[nameof(SharedResources.Detail_UnexpectedError)].Value)
		};

		if (context.Response.HasStarted) return;

		context.Response.StatusCode = status;
		context.Response.ContentType = "application/problem+json";

		var problem = new ProblemDetails
		{
			Status = status,
			Title = title,
			Detail = detail
		};

		if (context.Items.TryGetValue("CorrelationId", out var correlationId))
			problem.Extensions["correlationId"] = correlationId;

		var opts = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
		await context.Response.WriteAsync(JsonSerializer.Serialize(problem, opts));
	}
}
