using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetSecurityIncidentsQuery"/>.
/// </summary>
public sealed class GetSecurityIncidentsQueryHandler
	: IRequestHandler<GetSecurityIncidentsQuery, Result<IReadOnlyList<SecurityIncidentDto>>>
{
	private readonly ISecurityIncidentRepository _incidents;

	public GetSecurityIncidentsQueryHandler(ISecurityIncidentRepository incidents)
		=> _incidents = incidents;

	public async Task<Result<IReadOnlyList<SecurityIncidentDto>>> Handle(
		GetSecurityIncidentsQuery request, CancellationToken cancellationToken)
	{
		var entities = await _incidents.GetActiveAsync(cancellationToken);
		var dtos = entities.Select(SecurityIncidentDto.FromEntity).ToList();
		return Result.Success<IReadOnlyList<SecurityIncidentDto>>(dtos);
	}
}
