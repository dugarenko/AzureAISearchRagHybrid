using AzureAISearchRagHybrid.Application.Common.Behaviors;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Globalization;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public record PerfTestRequest(string Name);

public partial class PerformanceBehaviorTests
{
	private readonly Mock<ILogger<PerformanceBehavior<PerfTestRequest, string>>> _loggerMock = new();
	private readonly Mock<ILogLocalizationService> _logLocMock = new();
	private readonly PerformanceBehavior<PerfTestRequest, string> _behavior;

	public PerformanceBehaviorTests()
	{
		_logLocMock
			.Setup(s => s.GetCultureAsync(default))
			.ReturnsAsync(new CultureInfo("en"));

		_behavior = new PerformanceBehavior<PerfTestRequest, string>(_loggerMock.Object, _logLocMock.Object);
	}
}
