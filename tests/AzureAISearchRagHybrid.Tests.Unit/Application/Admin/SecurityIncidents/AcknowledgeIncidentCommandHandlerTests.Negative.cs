using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class AcknowledgeIncidentCommandHandlerTests
{
	[Fact]
	public async Task Handle_AlreadyResolved_ShouldReturnConflict()
	{
		var incident = BuildIncident(status: SecurityIncidentStatus.Resolved);
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);

		var result = await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("SecurityIncident.AlreadyResolved");
	}

	[Fact]
	public async Task Handle_IncidentNotFound_ShouldReturnNotFound()
	{
		_incidentsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((SecurityIncident?)null);

		var result = await _handler.Handle(new AcknowledgeIncidentCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
		result.Error.Code.Should().Be("SecurityIncident.NotFound");
	}
}
