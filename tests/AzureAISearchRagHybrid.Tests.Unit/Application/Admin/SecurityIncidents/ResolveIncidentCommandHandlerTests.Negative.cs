using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class ResolveIncidentCommandHandlerTests
{
	[Fact]
	public async Task Handle_IncidentNotFound_ShouldReturnNotFound()
	{
		_incidentsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((SecurityIncident?)null);

		var result = await _handler.Handle(new ResolveIncidentCommand(99, null), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
		result.Error.Code.Should().Be("SecurityIncident.NotFound");
	}
}
