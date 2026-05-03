using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium refresh tokenów.
/// </summary>
internal sealed class RefreshTokenRepository : BaseRepository, IRefreshTokenRepository
{
	public RefreshTokenRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <inheritdoc />
	public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
		=> await _context.RefreshTokens
			.Include(t => t.User)
			.FirstOrDefaultAsync(t => t.Token == token, cancellationToken);

	/// <inheritdoc />
	public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default)
	{
		await _context.RefreshTokens.AddAsync(token, cancellationToken);
	}

	/// <inheritdoc />
	public async Task RevokeAsync(string token, string? replacedByToken, CancellationToken cancellationToken = default)
	{
		var entity = await _context.RefreshTokens
			.FirstOrDefaultAsync(t => t.Token == token, cancellationToken);

		if (entity is null) return;

		entity.IsRevoked = true;
		entity.RevokedAt = DateTime.UtcNow;
		entity.ReplacedByToken = replacedByToken;
		_context.RefreshTokens.Update(entity);
	}

	/// <inheritdoc />
	public async Task RevokeAllByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default)
	{
		var tokens = await _context.RefreshTokens
			.Where(t => t.FamilyId == familyId && !t.IsRevoked)
			.ToListAsync(cancellationToken);

		var revokedAt = DateTime.UtcNow;
		foreach (var t in tokens)
		{
			t.IsRevoked = true;
			t.RevokedAt = revokedAt;
		}
	}

	/// <inheritdoc />
	public async Task RevokeAllByUserAsync(int userId, CancellationToken cancellationToken = default)
	{
		var tokens = await _context.RefreshTokens
			.Where(t => t.UserId == userId && !t.IsRevoked)
			.ToListAsync(cancellationToken);

		var revokedAt = DateTime.UtcNow;
		foreach (var t in tokens)
		{
			t.IsRevoked = true;
			t.RevokedAt = revokedAt;
		}
	}
}
