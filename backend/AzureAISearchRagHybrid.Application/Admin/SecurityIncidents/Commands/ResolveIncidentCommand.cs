using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;

/// <summary>
/// Rozwiązuje incydent bezpieczeństwa — znika z dashboardu.
/// Opcjonalna notatka wyjaśnia jak sprawa została obsłużona.
/// </summary>
public sealed record ResolveIncidentCommand(int IncidentId, string? ResolutionNote) : IRequest<Result>;
