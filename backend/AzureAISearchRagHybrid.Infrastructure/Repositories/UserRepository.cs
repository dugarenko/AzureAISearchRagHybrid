using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium użytkowników, zapewniające operacje CRUD oraz wyszukiwanie
/// według różnych kryteriów (email, token aktywacyjny, role).
/// </summary>
internal sealed class UserRepository : BaseRepository, IUserRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="UserRepository"/>.
	/// </summary>
	public UserRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca użytkownika o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca użytkownika o podanym adresie e-mail lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
		=> await _context.Users.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

	/// <summary>Zwraca użytkownika wraz z rolami lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<User?> GetWithRolesAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Users
			.Include(x => x.UserRoles)
				.ThenInclude(ur => ur.Role)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca użytkownika wraz z ustawieniami osobistymi lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<User?> GetWithSettingsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Users
			.Include(x => x.UserSetting)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>
	/// Zwraca stronicowana listę użytkowników (bez administratorów),
	/// opcjonalnie włączając nieaktywnych.
	/// </summary>
	public async Task<PagedResult<User>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = _context.Users
			.Where(x => !x.UserRoles.Any(ur => ur.Role.Name == RoleNames.Admin));

		if (!includeInactive)
			query = query.Where(x => x.IsActive);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.Include(x => x.UserRoles)
				.ThenInclude(ur => ur.Role)
			.OrderBy(x => x.LastName)
			.ThenBy(x => x.FirstName)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<User>(items, totalCount, page, pageSize);
	}

	/// <summary>Dodaje nowego użytkownika do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
	{
		await _context.Users.AddAsync(user, cancellationToken);
		return user;
	}

	/// <summary>Aktualizuje dane użytkownika w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
	{
		_context.Users.Update(user);
		return Task.CompletedTask;
	}

	/// <summary>Oznacza użytkownika jako usuniętego i dezaktywuje go (miękkie usuwanie).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var user = await _context.Users
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

		if (user is not null)
		{
			user.IsDeleted = true;
			user.IsActive = false;
			_context.Users.Update(user);
		}
	}

	/// <summary>Blokuje lub odblokowuje użytkownika o podanym identyfikatorze.</summary>
	public async Task SetBlockedAsync(int id, bool isBlocked, string modifiedBy, DateTime modifiedAt, CancellationToken cancellationToken = default)
	{
		var user = await _context.Users
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

		if (user is not null)
		{
			user.IsBlocked = isBlocked;
			user.ModifiedAt = modifiedAt;
			user.ModifiedBy = modifiedBy;
			_context.Users.Update(user);
		}
	}

	/// <summary>Sprawdza, czy użytkownik o podanym adresie e-mail już istnieje.</summary>
	public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
		=> await _context.Users.AnyAsync(x => x.Email == email, cancellationToken);

	/// <summary>Zwraca użytkownika na podstawie tokenu aktywacyjnego (również usuniętych) lub <c>null</c>.</summary>
	public async Task<User?> GetByActivationTokenAsync(string token, CancellationToken cancellationToken = default)
		=> await _context.Users
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.ActivationToken == token, cancellationToken);

	/// <summary>Sprawdza, czy użytkownik o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Users.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca listę nazw ról przypisanych do użytkownika.</summary>
	public async Task<IReadOnlyList<string>> GetRoleNamesAsync(int userId, CancellationToken cancellationToken = default)
	{
		var user = await _context.Users
			.Include(x => x.UserRoles)
				.ThenInclude(ur => ur.Role)
			.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

		if (user is null)
			return Array.Empty<string>();

		return user.UserRoles
			.Select(ur => ur.Role.Name)
			.ToList()
			.AsReadOnly();
	}
}
