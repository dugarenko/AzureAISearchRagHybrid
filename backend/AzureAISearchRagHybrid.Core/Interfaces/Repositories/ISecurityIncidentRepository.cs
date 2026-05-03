using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium incydentów bezpieczeństwa.
/// </summary>
public interface ISecurityIncidentRepository : IRepository
{
	/// <summary>Zwraca incydent po identyfikatorze lub null gdy nie istnieje.</summary>
	Task<SecurityIncident?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca wszystkie aktywne i odnotowane incydenty (Status != Resolved) posortowane malejąco po dacie wykrycia.</summary>
	Task<IReadOnlyList<SecurityIncident>> GetActiveAsync(CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy incydent bezpieczeństwa.</summary>
	Task AddAsync(SecurityIncident incident, CancellationToken cancellationToken = default);

	/// <summary>Aktualizuje istniejący incydent (status, notatki).</summary>
	Task UpdateAsync(SecurityIncident incident, CancellationToken cancellationToken = default);
}
