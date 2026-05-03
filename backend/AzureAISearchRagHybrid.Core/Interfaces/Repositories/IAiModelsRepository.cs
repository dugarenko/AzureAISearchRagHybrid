using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium modeli AI (<see cref="AiModel"/>).
/// </summary>
public interface IAiModelsRepository : IRepository
{
	/// <summary>Zwraca wszystkie aktywne modele z załadowanym typem (do list rozwijanych).</summary>
	Task<IReadOnlyList<AiModel>> GetAllActiveWithTypeAsync(CancellationToken cancellationToken = default);

	/// <summary>Zwraca WSZYSTKIE modele (aktywne i nieaktywne) z typem — do listy CRUD w panelu administracyjnym.</summary>
	Task<IReadOnlyList<AiModel>> GetAllWithTypeAsync(CancellationToken cancellationToken = default);

	/// <summary>Zwraca model po identyfikatorze z załadowanym typem lub null.</summary>
	Task<AiModel?> GetByIdWithTypeAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy istnieje model o podanej nazwie w danym typie.</summary>
	Task<bool> NameExistsInTypeAsync(string name, int typeId, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy istnieje model o podanej nazwie w danym typie z wykluczeniem podanego id.</summary>
	Task<bool> NameExistsInTypeAsync(string name, int typeId, int excludeId, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy model o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy model jest używany przez któreś ustawienie RAG.</summary>
	Task<bool> IsUsedByRagSettingsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy model AI.</summary>
	Task<AiModel> AddAsync(AiModel model, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje model AI.</summary>
	Task UpdateAsync(AiModel model, CancellationToken cancellationToken = default);
	/// <summary>Usuwa model AI.</summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
