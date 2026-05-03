using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public partial class PerformanceBehaviorTests
{
	[Fact]
	public async Task Handle_FastRequest_ShouldReturnResponse()
	{
		var result = await _behavior.Handle(
			new PerfTestRequest("test"),
			_ => Task.FromResult("response"),
			default);

		result.Should().Be("response");
	}

	[Fact]
	public async Task Handle_FastRequest_ShouldNotLogWarning()
	{
		await _behavior.Handle(
			new PerfTestRequest("test"),
			_ => Task.FromResult("response"),
			default);

		_loggerMock.Verify(
			x => x.Log(
				LogLevel.Warning,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) => true),
				null,
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
			Times.Never);
	}

	[Fact]
	public async Task Handle_SlowRequest_ShouldLogWarning()
	{
		await _behavior.Handle(
			new PerfTestRequest("slow"),
			async _ => { await Task.Delay(550); return "slow-response"; },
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
	public async Task Handle_SlowRequest_ShouldStillReturnResponse()
	{
		var result = await _behavior.Handle(
			new PerfTestRequest("slow"),
			async _ => { await Task.Delay(550); return "delayed-response"; },
			default);

		result.Should().Be("delayed-response");
	}
}
