using AzureAISearchRagHybrid.Application.Common.Behaviors;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System.Globalization;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public record LogTestRequest(string Name, string? Password = null);
public record LogSensitiveRequest(string Name, string Password, string Token, string ApiKey);

public partial class LoggingBehaviorTests
{
	private readonly Mock<ILogger<LoggingBehavior<LogTestRequest, Result<string>>>> _loggerMock = new();
	private readonly Mock<ILogLocalizationService> _logLocMock = new();
	private readonly LoggingBehavior<LogTestRequest, Result<string>> _behavior;

	public LoggingBehaviorTests()
	{
		_logLocMock
			.Setup(s => s.GetCultureAsync(default))
			.ReturnsAsync(new CultureInfo("en"));

		_behavior = new LoggingBehavior<LogTestRequest, Result<string>>(_loggerMock.Object, _logLocMock.Object);
	}

}
