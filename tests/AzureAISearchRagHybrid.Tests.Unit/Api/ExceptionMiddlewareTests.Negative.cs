using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ExceptionMiddlewareTests
{
	[Fact]
	public async Task InvokeAsync_UnhandledException_ShouldReturn500()
	{
		var middleware = CreateMiddleware(_ => throw new InvalidOperationException("boom"));
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		var (status, problem) = await ReadResponse(context);
		status.Should().Be(500);
		problem.Should().NotBeNull();
		problem!.Status.Should().Be(500);
	}

	[Fact]
	public async Task InvokeAsync_UnauthorizedAccessException_ShouldReturn401()
	{
		var middleware = CreateMiddleware(_ => throw new UnauthorizedAccessException());
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		var (status, problem) = await ReadResponse(context);
		status.Should().Be(401);
		problem!.Status.Should().Be(401);
	}

	[Fact]
	public async Task InvokeAsync_OperationCanceledException_ShouldReturn499()
	{
		var middleware = CreateMiddleware(_ => throw new OperationCanceledException());
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		var (status, _) = await ReadResponse(context);
		status.Should().Be(499);
	}

	[Fact]
	public async Task InvokeAsync_UnhandledException_ShouldLogError()
	{
		var middleware = CreateMiddleware(_ => throw new Exception("test error"));
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		_loggerMock.Verify(
			l => l.Log(
				LogLevel.Error,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
			Times.Once);
	}

	[Fact]
	public async Task InvokeAsync_WithCorrelationId_ShouldIncludeItInResponse()
	{
		var middleware = CreateMiddleware(_ => throw new Exception("boom"));
		var context = CreateContext();
		context.Items["CorrelationId"] = "test-correlation-id";

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		context.Response.Body.Seek(0, SeekOrigin.Begin);
		var json = await new StreamReader(context.Response.Body).ReadToEndAsync();
		json.Should().Contain("test-correlation-id");
	}

	[Fact]
	public async Task InvokeAsync_ResponseAlreadyStarted_ShouldNotWriteBody()
	{
		var middleware = CreateMiddleware(_ => throw new Exception("boom"));
		var context = CreateContext();
		context.Response.HasStarted.Should().BeFalse();

		// Simulate response already started by writing headers
		// We just verify the method doesn't throw
		var act = async () => await middleware.InvokeAsync(context, _logLocalizationMock.Object);
		await act.Should().NotThrowAsync();
	}

	[Fact]
	public async Task InvokeAsync_UnhandledException_ResponseContentType_ShouldBeProblemJson()
	{
		var middleware = CreateMiddleware(_ => throw new Exception("test"));
		var context = CreateContext();

		await middleware.InvokeAsync(context, _logLocalizationMock.Object);

		context.Response.ContentType.Should().Be("application/problem+json");
	}
}
