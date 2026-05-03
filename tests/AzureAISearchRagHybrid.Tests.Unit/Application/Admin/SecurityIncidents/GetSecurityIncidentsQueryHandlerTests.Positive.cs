using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class GetSecurityIncidentsQueryHandlerTests
{
	[Fact]
	public async Task Handle_NoIncidents_ShouldReturnEmptyList()
	{
		_incidentsMock
			.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync([]);

		var result = await _handler.Handle(new GetSecurityIncidentsQuery(), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_WithIncidents_ShouldReturnCorrectCount()
	{
		_incidentsMock
			.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync([BuildIncident(1), BuildIncident(2)]);

		var result = await _handler.Handle(new GetSecurityIncidentsQuery(), default);

		result.Value.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_WithIncident_ShouldMapEntityToDto()
	{
		var incident = BuildIncident(id: 5, status: SecurityIncidentStatus.Acknowledged, email: "jan@example.com");
		_incidentsMock
			.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync([incident]);

		var result = await _handler.Handle(new GetSecurityIncidentsQuery(), default);

		var dto = result.Value[0];
		dto.Id.Should().Be(5);
		dto.Status.Should().Be(nameof(SecurityIncidentStatus.Acknowledged));
		dto.Type.Should().Be(nameof(SecurityIncidentType.TokenTheft));
		dto.UserEmail.Should().Be("jan@example.com");
	}

	[Fact]
	public async Task Handle_ShouldCallGetActiveAsyncOnce()
	{
		_incidentsMock
			.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync([]);

		await _handler.Handle(new GetSecurityIncidentsQuery(), default);

		_incidentsMock.Verify(r => r.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
	}
}
