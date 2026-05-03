using Serilog.Context;

namespace AzureAISearchRagHybrid.Api.Middleware;

/// <summary>
/// Middleware odpowiedzialne za obsługę nagłówka korelacji żądań HTTP (<c>X-Correlation-ID</c>).
/// Odczytuje istniejący identyfikator korelacji z nagłówka lub generuje nowy,
/// a następnie propaguje go do kontekstu żądania, odpowiedzi oraz logów.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
	private const string CorrelationIdHeader = "X-Correlation-ID";

	/// <summary>
	/// Przetwarza żądanie HTTP: ustawia identyfikator korelacji w kontekście,
	/// dodaje go do nagłówka odpowiedzi oraz wzbogaca zakres logowania.
	/// </summary>
	/// <param name="context">Kontekst bieżącego żądania HTTP.</param>
	public async Task InvokeAsync(HttpContext context)
	{
		var correlationId = GetOrGenerateCorrelationId(context);

		context.Items["CorrelationId"] = correlationId;
		context.Response.OnStarting(() =>
		{
			if (!context.Response.Headers.ContainsKey(CorrelationIdHeader))
				context.Response.Headers[CorrelationIdHeader] = correlationId;
			return Task.CompletedTask;
		});

		using (LogContext.PushProperty("CorrelationId", correlationId))
		{
			await next(context);
		}
	}

	/// <summary>
	/// Pobiera identyfikator korelacji z nagłówka żądania lub generuje nowy w formacie GUID.
	/// </summary>
	/// <param name="context">Kontekst bieżącego żądania HTTP.</param>
	/// <returns>Istniejący lub nowo wygenerowany identyfikator korelacji.</returns>
	private static string GetOrGenerateCorrelationId(HttpContext context)
	{
		if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var existingId)
			&& !string.IsNullOrWhiteSpace(existingId))
		{
			return existingId.ToString();
		}

		return Guid.NewGuid().ToString("D");
	}
}
