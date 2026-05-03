using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class GetSecurityIncidentsQueryHandlerTests
{
	private readonly Mock<ISecurityIncidentRepository> _incidentsMock = new();
	private readonly GetSecurityIncidentsQueryHandler _handler;

	public GetSecurityIncidentsQueryHandlerTests()
		=> _handler = new GetSecurityIncidentsQueryHandler(_incidentsMock.Object);

	private static SecurityIncident BuildIncident(
		int id = 1,
		SecurityIncidentStatus status = SecurityIncidentStatus.Active,
		string email = "user@example.com") => new()
		{
			Id = id,
			Type = (int)SecurityIncidentType.TokenTheft,
			Status = (int)status,
			UserId = 1,
			UserEmail = email,
			DetectedAt = DateTime.UtcNow,
			IpAddress = "127.0.0.1"
		};
}
