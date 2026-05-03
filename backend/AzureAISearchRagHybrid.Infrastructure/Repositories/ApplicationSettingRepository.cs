using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium ustawień aplikacji, zapewniające dostęp do konfigurowalnych
/// parametrów systemu przechowywanych w bazie danych jako pary klucz-wartość.
/// </summary>
internal sealed class ApplicationSettingRepository : BaseRepository, IApplicationSettingRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="ApplicationSettingRepository"/>.
	/// </summary>
	public ApplicationSettingRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca ustawienie aplikacji o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<ApplicationSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.ApplicationSettings.FindAsync([id], cancellationToken);

	/// <summary>Zwraca ustawienie aplikacji o podanym kluczu lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<ApplicationSetting?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
		=> await _context.ApplicationSettings
			.FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

	/// <summary>Zwraca wszystkie ustawienia aplikacji posortowane według klucza.</summary>
	public async Task<IReadOnlyList<ApplicationSetting>> GetAllAsync(CancellationToken cancellationToken = default)
		=> await _context.ApplicationSettings
			.OrderBy(s => s.Key)
			.ToListAsync(cancellationToken);

	/// <summary>Śledzi zmiany encji w kontekście EF Core (bez zapisu — wymagane SaveChanges).</summary>
	public async Task UpdateAsync(ApplicationSetting setting, CancellationToken cancellationToken = default)
	{
		_context.ApplicationSettings.Update(setting);
	}
}
