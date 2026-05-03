using AzureAISearchRagHybrid.Api.Middleware;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text.Json;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ExceptionMiddlewareTests
{
	private readonly Mock<ILogger<ExceptionMiddleware>> _loggerMock = new();
	private readonly Mock<IStringLocalizer<SharedResources>> _localizerMock = new();
	private readonly Mock<ILogLocalizationService> _logLocalizationMock = new();

	public ExceptionMiddlewareTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_logLocalizationMock
			.Setup(s => s.GetCultureAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(System.Globalization.CultureInfo.InvariantCulture);
	}

	private ExceptionMiddleware CreateMiddleware(RequestDelegate next) =>
		new(next, _loggerMock.Object, _localizerMock.Object);

	private DefaultHttpContext CreateContext()
	{
		var context = new DefaultHttpContext();
		context.Response.Body = new MemoryStream();
		context.RequestServices = new ServiceProviderMock(_logLocalizationMock.Object);
		return context;
	}

	private static async Task<(int StatusCode, ProblemDetails? Problem)> ReadResponse(HttpContext context)
	{
		context.Response.Body.Seek(0, SeekOrigin.Begin);
		var json = await new StreamReader(context.Response.Body).ReadToEndAsync();
		var problem = string.IsNullOrEmpty(json)
			? null
			: JsonSerializer.Deserialize<ProblemDetails>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
		return (context.Response.StatusCode, problem);
	}

	private sealed class ServiceProviderMock(ILogLocalizationService logLocalization) : IServiceProvider
	{
		public object? GetService(Type serviceType)
		{
			if (serviceType == typeof(ILogLocalizationService))
			{
				return logLocalization;
			}
			return null;
		}
	}
}
