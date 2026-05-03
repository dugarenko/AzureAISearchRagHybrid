using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class CorrelationIdMiddlewareTests
{
	[Fact]
	public async Task InvokeAsync_NoIncomingHeader_ShouldGenerateCorrelationId()
	{
		string? capturedId = null;
		var middleware = CreateMiddleware(ctx =>
		{
			capturedId = ctx.Items["CorrelationId"] as string;
			return Task.CompletedTask;
		});
		var context = CreateContext();

		await middleware.InvokeAsync(context);

		capturedId.Should().NotBeNullOrEmpty();
		Guid.TryParse(capturedId, out _).Should().BeTrue();
	}

	[Fact]
	public async Task InvokeAsync_WithIncomingHeader_ShouldReuseCorrelationId()
	{
		const string existingId = "my-existing-correlation-id";
		string? capturedId = null;
		var middleware = CreateMiddleware(ctx =>
		{
			capturedId = ctx.Items["CorrelationId"] as string;
			return Task.CompletedTask;
		});
		var context = CreateContext(existingId);

		await middleware.InvokeAsync(context);

		capturedId.Should().Be(existingId);
	}

	[Fact]
	public async Task InvokeAsync_WithIncomingHeader_CorrelationIdStoredInItemsMatchesHeader()
	{
		// Verifies that the same correlation ID used in context.Items is the one from the incoming header.
		// The actual response header injection via OnStarting requires an integration test.
		var middleware = CreateMiddleware(_ => Task.CompletedTask);
		var context = CreateContext("abc-123");

		await middleware.InvokeAsync(context);

		context.Items["CorrelationId"].Should().Be("abc-123");
	}

	[Fact]
	public async Task InvokeAsync_ShouldStoreCorrelationIdInContextItems()
	{
		var middleware = CreateMiddleware(_ => Task.CompletedTask);
		var context = CreateContext("stored-id");

		await middleware.InvokeAsync(context);

		context.Items["CorrelationId"].Should().Be("stored-id");
	}

	[Fact]
	public async Task InvokeAsync_ShouldCallNext()
	{
		var called = false;
		var middleware = CreateMiddleware(_ =>
		{
			called = true;
			return Task.CompletedTask;
		});
		var context = CreateContext();

		await middleware.InvokeAsync(context);

		called.Should().BeTrue();
	}

	[Fact]
	public async Task InvokeAsync_TwoRequests_ShouldGenerateDifferentCorrelationIds()
	{
		var ids = new List<string>();
		var middleware = CreateMiddleware(ctx =>
		{
			ids.Add(ctx.Items["CorrelationId"] as string ?? "");
			return Task.CompletedTask;
		});

		await middleware.InvokeAsync(CreateContext());
		await middleware.InvokeAsync(CreateContext());

		ids.Should().HaveCount(2);
		ids[0].Should().NotBe(ids[1]);
	}
}
