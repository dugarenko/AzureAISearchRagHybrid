using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium ustawień aplikacji (<see cref="ApplicationSetting"/>).
/// </summary>
public interface IApplicationSettingRepository
{
	/// <summary>Zwraca ustawienie po identyfikatorze lub null.</summary>
	Task<ApplicationSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
	/// <summary>Zwraca ustawienie po kluczu lub null.</summary>
	Task<ApplicationSetting?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
	/// <summary>Zwraca wszystkie ustawienia aplikacji.</summary>
	Task<IReadOnlyList<ApplicationSetting>> GetAllAsync(CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje wartość ustawienia.</summary>
	Task UpdateAsync(ApplicationSetting setting, CancellationToken cancellationToken = default);
	/// <summary>Zapisuje wszystkie śledzone zmiany w bazie danych.</summary>
	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
