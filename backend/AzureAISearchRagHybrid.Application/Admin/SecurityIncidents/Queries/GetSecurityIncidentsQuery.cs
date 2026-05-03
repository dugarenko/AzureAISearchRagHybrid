using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Queries;

/// <summary>
/// Zwraca aktywne i odnotowane incydenty bezpieczeństwa (Status != Resolved).
/// </summary>
public sealed record GetSecurityIncidentsQuery : IRequest<Result<IReadOnlyList<SecurityIncidentDto>>>;
