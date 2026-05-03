using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SecurityIncidents;

public partial class ResolveIncidentCommandHandlerTests
{
	private readonly Mock<ISecurityIncidentRepository> _incidentsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly ResolveIncidentCommandHandler _handler;

	public ResolveIncidentCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_currentUserMock.Setup(u => u.Email).Returns("admin@test.com");

		_handler = new ResolveIncidentCommandHandler(
			_incidentsMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private static SecurityIncident BuildIncident(
		int id = 1,
		SecurityIncidentStatus status = SecurityIncidentStatus.Active) => new()
		{
			Id = id,
			Type = (int)SecurityIncidentType.TokenTheft,
			Status = (int)status,
			UserId = 2,
			UserEmail = "victim@example.com",
			DetectedAt = DateTime.UtcNow
		};
}
