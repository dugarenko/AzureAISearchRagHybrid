using AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Diagnostics;

public partial class GetDiagnosticsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequest_SystemHealthy_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_diagnosticsMock
			.Setup(s => s.GetDiagnosticsAsync(default))
			.ReturnsAsync(Result.Success(BuildHealthyResult()));

		var result = await _handler.Handle(new GetDiagnosticsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminRequest_SystemHealthy_ShouldReturnMappedDto()
	{
		SetupAdminUser();
		_diagnosticsMock
			.Setup(s => s.GetDiagnosticsAsync(default))
			.ReturnsAsync(Result.Success(BuildHealthyResult()));

		var result = await _handler.Handle(new GetDiagnosticsQuery(), default);

		result.Value.IsHealthy.Should().BeTrue();
		result.Value.Status.Should().Be(SystemHealthStatus.Healthy.ToString());
		result.Value.Components.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_AdminRequest_DegradedSystem_ShouldReturnIsHealthyFalse()
	{
		SetupAdminUser();
		var degraded = new DiagnosticsResult
		{
			OverallStatus = SystemHealthStatus.Degraded,
			CheckedAt = DateTime.UtcNow,
			Components = Array.Empty<ComponentHealth>()
		};
		_diagnosticsMock
			.Setup(s => s.GetDiagnosticsAsync(default))
			.ReturnsAsync(Result.Success(degraded));

		var result = await _handler.Handle(new GetDiagnosticsQuery(), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.IsHealthy.Should().BeFalse();
	}
}
