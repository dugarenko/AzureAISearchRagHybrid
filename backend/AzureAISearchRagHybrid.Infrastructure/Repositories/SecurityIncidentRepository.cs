using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium incydentów bezpieczeństwa.
/// </summary>
internal sealed class SecurityIncidentRepository : BaseRepository, ISecurityIncidentRepository
{
	public SecurityIncidentRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <inheritdoc />
	public async Task<SecurityIncident?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.SecurityIncidents.FindAsync([id], cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<SecurityIncident>> GetActiveAsync(CancellationToken cancellationToken = default)
		=> await _context.SecurityIncidents
			.Where(i => i.Status != (int)SecurityIncidentStatus.Resolved)
			.OrderByDescending(i => i.DetectedAt)
			.ToListAsync(cancellationToken);

	/// <inheritdoc />
	public async Task AddAsync(SecurityIncident incident, CancellationToken cancellationToken = default)
	{
		await _context.SecurityIncidents.AddAsync(incident, cancellationToken);
	}

	/// <inheritdoc />
	public async Task UpdateAsync(SecurityIncident incident, CancellationToken cancellationToken = default)
	{
		_context.SecurityIncidents.Update(incident);
	}
}
