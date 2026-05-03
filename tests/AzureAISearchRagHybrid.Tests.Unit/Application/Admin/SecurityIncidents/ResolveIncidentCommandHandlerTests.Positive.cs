using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class ResolveIncidentCommandHandlerTests
{
	[Fact]
	public async Task Handle_ActiveIncident_ShouldReturnSuccess()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new ResolveIncidentCommand(1, "Handled"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldSetResolvedStatus()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ResolveIncidentCommand(1, "Note"), default);

		incident.Status.Should().Be((int)SecurityIncidentStatus.Resolved);
		incident.ResolvedAt.Should().NotBeNull();
		incident.ResolvedBy.Should().Be("admin@test.com");
		incident.ResolutionNote.Should().Be("Note");
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldSetModifiedAtAndModifiedBy()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new ResolveIncidentCommand(1, "Note"), default);

		incident.ModifiedAt.Should().BeOnOrAfter(before);
		incident.ModifiedBy.Should().Be("admin@test.com");
	}

	[Fact]
	public async Task Handle_ActiveIncident_ShouldAutoFillAcknowledge()
	{
		var incident = BuildIncident();
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ResolveIncidentCommand(1, null), default);

		incident.AcknowledgedAt.Should().NotBeNull();
		incident.AcknowledgedBy.Should().Be("admin@test.com");
	}

	[Fact]
	public async Task Handle_AcknowledgedIncident_ShouldNotOverwriteAcknowledgeFields()
	{
		var incident = BuildIncident(status: SecurityIncidentStatus.Acknowledged);
		var originalAckAt = DateTime.UtcNow.AddMinutes(-10);
		incident.AcknowledgedAt = originalAckAt;
		incident.AcknowledgedBy = "other-admin@test.com";
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);
		_incidentsMock.Setup(r => r.UpdateAsync(incident, default)).Returns(Task.CompletedTask);
		_incidentsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ResolveIncidentCommand(1, null), default);

		incident.AcknowledgedAt.Should().Be(originalAckAt);
		incident.AcknowledgedBy.Should().Be("other-admin@test.com");
	}

	[Fact]
	public async Task Handle_AlreadyResolved_ShouldReturnSuccessWithoutUpdate()
	{
		var incident = BuildIncident(status: SecurityIncidentStatus.Resolved);
		_incidentsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(incident);

		var result = await _handler.Handle(new ResolveIncidentCommand(1, null), default);

		result.IsSuccess.Should().BeTrue();
		_incidentsMock.Verify(r => r.UpdateAsync(It.IsAny<SecurityIncident>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
