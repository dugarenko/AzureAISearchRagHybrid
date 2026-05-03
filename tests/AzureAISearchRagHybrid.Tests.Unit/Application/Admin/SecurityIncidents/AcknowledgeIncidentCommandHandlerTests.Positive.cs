using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class AcknowledgeIncidentCommandHandlerTests
{
	[Fact]
	public async Task Handle_ActiveIncident_ShouldReturnSuccess()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldSetAcknowledgedStatus()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		incident.Status.Should().Be((int)SecurityIncidentStatus.Acknowledged);
		incident.AcknowledgedAt.Should().NotBeNull();
		incident.AcknowledgedBy.Should().Be("admin@test.com");
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldSetModifiedAtAndModifiedBy()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		incident.ModifiedAt.Should().BeOnOrAfter(before);
		incident.ModifiedBy.Should().Be("admin@test.com");
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldCallUpdateAndSave()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		_incidentsMock.Verify(r => r.UpdateAsync(incident, default), Times.Once);
		_incidentsMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}

	[Fact]
	public async Task Handle_AlreadyAcknowledged_ShouldReturnSuccessWithoutUpdate()
	{
		var incident = BuildIncident(status: SecurityIncidentStatus.Acknowledged);
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);

		var result = await _handler.Handle(new AcknowledgeIncidentCommand(1), default);

		result.IsSuccess.Should().BeTrue();
		_incidentsMock.Verify(r => r.UpdateAsync(It.IsAny<SecurityIncident>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
