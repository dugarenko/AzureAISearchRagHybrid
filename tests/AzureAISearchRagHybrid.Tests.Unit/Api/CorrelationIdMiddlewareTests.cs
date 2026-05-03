using AzureAISearchRagHybrid.Api.Middleware;
using Microsoft.AspNetCore.Http;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class CorrelationIdMiddlewareTests
{
	private const string CorrelationIdHeader = "X-Correlation-ID";

	private static CorrelationIdMiddleware CreateMiddleware(RequestDelegate next) =>
		new(next);

	private static DefaultHttpContext CreateContext(string? incomingCorrelationId = null)
	{
		var context = new DefaultHttpContext();
		context.Response.Body = new MemoryStream();

		if (incomingCorrelationId is not null)
		{
			context.Request.Headers[CorrelationIdHeader] = incomingCorrelationId;
		}

		return context;
	}
}
