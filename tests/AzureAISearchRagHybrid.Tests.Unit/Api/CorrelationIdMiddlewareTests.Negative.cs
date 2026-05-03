using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class CorrelationIdMiddlewareTests
{
	[Fact]
	public async Task InvokeAsync_WithWhitespaceHeader_ShouldGenerateNewCorrelationId()
	{
		string? capturedId = null;
		var middleware = CreateMiddleware(ctx =>
		{
			capturedId = ctx.Items["CorrelationId"] as string;
			return Task.CompletedTask;
		});
		var context = CreateContext("   ");

		await middleware.InvokeAsync(context);

		capturedId.Should().NotBeNullOrEmpty();
		capturedId.Should().NotBe("   ");
	}
}
