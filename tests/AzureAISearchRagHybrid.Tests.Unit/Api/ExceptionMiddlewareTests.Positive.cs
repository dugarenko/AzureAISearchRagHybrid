using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ExceptionMiddlewareTests
{
	[Fact]
	public async Task InvokeAsync_NoException_ShouldPassThrough()
	{
		var middleware = CreateMiddleware(_ => Task.CompletedTask);
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		context.Response.StatusCode.Should().Be(200);
	}
}
