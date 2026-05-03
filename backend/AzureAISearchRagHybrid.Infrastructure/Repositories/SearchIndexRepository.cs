using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium indeksów wyszukiwania, zapewniające operacje CRUD na konfiguracjach
/// indeksów Azure AI Search przechowywanych w bazie danych.
/// </summary>
internal sealed class SearchIndexRepository : BaseRepository, ISearchIndexRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="SearchIndexRepository"/>.
	/// </summary>
	public SearchIndexRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer) : base(context, errLocalizer) { }

	/// <summary>Zwraca wszystkie indeksy wyszukiwania posortowane według kolejności i nazwy.</summary>
	public async Task<IReadOnlyList<SearchIndex>> GetAllAsync(CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes
			.OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca wszystkie aktywne indeksy wyszukiwania posortowane według kolejności i nazwy.</summary>
	public async Task<IReadOnlyList<SearchIndex>> GetAllActiveAsync(CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes
			.Where(x => x.IsActive)
			.OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca indeks wyszukiwania o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<SearchIndex?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes.FindAsync([id], cancellationToken);

	/// <summary>Sprawdza, czy indeks o podanej nazwie już istnieje w bazie danych.</summary>
	public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes.AnyAsync(x => x.Name == name, cancellationToken);

	/// <summary>Sprawdza, czy indeks o podanej nazwie już istnieje, pomijając wskazany rekord (walidacja przy edycji).</summary>
	public async Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes.AnyAsync(x => x.Name == name && x.Id != excludeId, cancellationToken);

	/// <summary>Sprawdza, czy indeks wyszukiwania o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.SearchIndexes.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>Sprawdza, czy indeks jest używany przez którekolwiek ustawienia RAG.</summary>
	public async Task<bool> IsUsedByRagSettingsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.RagSettings.AnyAsync(x => x.SearchIndexId == id, cancellationToken);

	/// <summary>Dodaje nowy indeks wyszukiwania do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<SearchIndex> AddAsync(SearchIndex searchIndex, CancellationToken cancellationToken = default)
	{
		await _context.SearchIndexes.AddAsync(searchIndex, cancellationToken);
		return searchIndex;
	}

	/// <summary>Aktualizuje indeks wyszukiwania w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(SearchIndex searchIndex, CancellationToken cancellationToken = default)
	{
		_context.SearchIndexes.Update(searchIndex);
		return Task.CompletedTask;
	}

	/// <summary>Usuwa indeks wyszukiwania o podanym identyfikatorze z bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var item = await _context.SearchIndexes.FindAsync([id], cancellationToken);
		if (item is not null)
			_context.SearchIndexes.Remove(item);
	}
}
