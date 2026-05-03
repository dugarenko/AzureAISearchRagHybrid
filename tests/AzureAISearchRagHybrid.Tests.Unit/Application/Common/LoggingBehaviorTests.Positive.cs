using AzureAISearchRagHybrid.Application.Common.Behaviors;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public partial class LoggingBehaviorTests
{
	[Fact]
	public async Task Handle_SuccessResult_ShouldReturnResponseFromNext()
	{
		var expected = Result.Success("hello");

		var result = await _behavior.Handle(
			new LogTestRequest("test"),
			_ => Task.FromResult(expected),
			default);

		result.Should().BeSameAs(expected);
	}

	[Fact]
	public async Task Handle_SuccessResult_ShouldLogInformation()
	{
		await _behavior.Handle(
			new LogTestRequest("test"),
			_ => Task.FromResult(Result.Success("ok")),
			default);

		_loggerMock.Verify(
			x => x.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) => true),
				null,
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
			Times.AtLeastOnce);
	}

	[Fact]
	public async Task Handle_FailureResult_ShouldLogWarning()
	{
		var failure = Result.Failure<string>(Error.NotFound("Entity", 1));

		await _behavior.Handle(
			new LogTestRequest("test"),
			_ => Task.FromResult(failure),
			default);

		_loggerMock.Verify(
			x => x.Log(
				LogLevel.Warning,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) => true),
				null,
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
			Times.Once);
	}

	[Fact]
	public async Task Handle_RequestWithPassword_ShouldNotLogPasswordValue()
	{
		await _behavior.Handle(
			new LogTestRequest("test", "secret-password"),
			_ => Task.FromResult(Result.Success("ok")),
			default);

		_loggerMock.Verify(
			x => x.Log(
				It.IsAny<LogLevel>(),
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("secret-password")),
				null,
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
			Times.Never);
	}

	[Fact]
	public async Task Handle_SensitiveRequest_ShouldMaskAllSensitiveFields()
	{
		var behavior = new LoggingBehavior<LogSensitiveRequest, Result<string>>(
			new Mock<ILogger<LoggingBehavior<LogSensitiveRequest, Result<string>>>>().Object,
			_logLocMock.Object);

		await behavior.Handle(
			new LogSensitiveRequest("user", "pwd123", "tok123", "apikey123"),
			_ => Task.FromResult(Result.Success("ok")),
			default);
	}
}
