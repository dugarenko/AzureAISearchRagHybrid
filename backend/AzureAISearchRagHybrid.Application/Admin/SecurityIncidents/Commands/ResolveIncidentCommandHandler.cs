using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="ResolveIncidentCommand"/>.
/// </summary>
public sealed class ResolveIncidentCommandHandler : IRequestHandler<ResolveIncidentCommand, Result>
{
	private readonly ISecurityIncidentRepository _incidents;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public ResolveIncidentCommandHandler(
		ISecurityIncidentRepository incidents,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_incidents = incidents;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(ResolveIncidentCommand request, CancellationToken cancellationToken)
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
			return Result.Success(); // idempotentne
		}

		incident.Status = (int)SecurityIncidentStatus.Resolved;
		incident.ResolvedAt = DateTime.UtcNow;
		incident.ResolvedBy = _currentUser.Email ?? _currentUser.DisplayName ?? "admin";
		incident.ResolutionNote = request.ResolutionNote;
		incident.ModifiedAt = incident.ResolvedAt;
		incident.ModifiedBy = incident.ResolvedBy;

		// Jeśli nie był odnotowany – wypełnij również Acknowledge
		if (incident.AcknowledgedAt is null)
		{
			incident.AcknowledgedAt = incident.ResolvedAt;
			incident.AcknowledgedBy = incident.ResolvedBy;
		}

		await _incidents.UpdateAsync(incident, cancellationToken);
		await _incidents.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
