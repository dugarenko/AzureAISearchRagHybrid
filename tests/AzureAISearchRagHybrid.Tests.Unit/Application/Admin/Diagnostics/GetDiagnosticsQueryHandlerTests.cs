using AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Diagnostics;

public partial class GetDiagnosticsQueryHandlerTests
{
	private readonly Mock<IDiagnosticsService> _diagnosticsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetDiagnosticsQueryHandler _handler;

	public GetDiagnosticsQueryHandlerTests()
	{
		_handler = new GetDiagnosticsQueryHandler(_diagnosticsMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static DiagnosticsResult BuildHealthyResult() => new()
	{
		OverallStatus = SystemHealthStatus.Healthy,
		CheckedAt = DateTime.UtcNow,
		Components = new[]
		{
			new ComponentHealth { Name = "Database",    Status = ComponentStatus.Healthy, LatencyMs = 5.0  },
			new ComponentHealth { Name = "AzureSearch", Status = ComponentStatus.Healthy, LatencyMs = 12.0 }
		}
	};
}
