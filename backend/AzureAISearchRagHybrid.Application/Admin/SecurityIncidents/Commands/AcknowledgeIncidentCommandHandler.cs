using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="AcknowledgeIncidentCommand"/>.
/// </summary>
public sealed class AcknowledgeIncidentCommandHandler : IRequestHandler<AcknowledgeIncidentCommand, Result>
{
	private readonly ISecurityIncidentRepository _incidents;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public AcknowledgeIncidentCommandHandler(
		ISecurityIncidentRepository incidents,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_incidents = incidents;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(AcknowledgeIncidentCommand request, CancellationToken cancellationToken)
	{
		var incident = await _incidents.GetByIdAsync(request.IncidentId, cancellationToken);

		if (incident is null)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.SecurityIncident_NotFound).Replace("_", "."),
					_localizer[nameof(ErrorMessages.SecurityIncident_NotFound)],
					ErrorType.NotFound));
		}

		if (incident.Status == (int)SecurityIncidentStatus.Resolved)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.SecurityIncident_AlreadyResolved).Replace("_", "."),
					_localizer[nameof(ErrorMessages.SecurityIncident_AlreadyResolved)],
					ErrorType.Conflict));
		}

		if (incident.Status == (int)SecurityIncidentStatus.Acknowledged)
		{
			return Result.Success(); // idempotentne
		}

		incident.Status = (int)SecurityIncidentStatus.Acknowledged;
		incident.AcknowledgedAt = DateTime.UtcNow;
		incident.AcknowledgedBy = _currentUser.Email ?? _currentUser.DisplayName ?? "admin";
		incident.ModifiedAt = incident.AcknowledgedAt;
		incident.ModifiedBy = incident.AcknowledgedBy;

		await _incidents.UpdateAsync(incident, cancellationToken);
		await _incidents.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
