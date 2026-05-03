using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;

/// <summary>
/// Oznacza incydent bezpieczeństwa jako odnotowany (Acknowledged).
/// Incydent pozostaje widoczny na dashboardzie, ale sygnalizuje że admin go widział.
/// </summary>
public sealed record AcknowledgeIncidentCommand(int IncidentId) : IRequest<Result>;
