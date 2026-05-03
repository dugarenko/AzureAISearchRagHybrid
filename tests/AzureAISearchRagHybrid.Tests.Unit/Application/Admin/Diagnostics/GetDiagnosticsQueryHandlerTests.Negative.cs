using AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Diagnostics;

public partial class GetDiagnosticsQueryHandlerTests
{
	[Fact]
	public async Task Handle_DiagnosticsServiceFails_ShouldReturnFailure()
	{
		SetupAdminUser();
		_diagnosticsMock
			.Setup(s => s.GetDiagnosticsAsync(default))
			.ReturnsAsync(Result.Failure<DiagnosticsResult>(Error.InternalServerError));

		var result = await _handler.Handle(new GetDiagnosticsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Internal);
	}

	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetDiagnosticsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}
}
