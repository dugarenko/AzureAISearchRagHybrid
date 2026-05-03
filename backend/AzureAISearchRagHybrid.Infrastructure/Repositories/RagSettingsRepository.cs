using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium ustawień RAG (Retrieval-Augmented Generation), zapewniające
/// dostęp do konfiguracji modeli AI, indeksów i parametrów generowania odpowiedzi.
/// </summary>
internal sealed class RagSettingsRepository : BaseRepository, IRagSettingsRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="RagSettingsRepository"/>.
	/// </summary>
	public RagSettingsRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca ustawienia RAG o podanym identyfikatorze wraz z modelami i indeksem lub <c>null</c>.</summary>
	public async Task<RagSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.RagSettings
			.Include(s => s.EmbeddingModel)
			.Include(s => s.ChatModel)
			.Include(s => s.SearchIndex)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca ustawienia RAG o podanej nazwie wraz z modelami i indeksem lub <c>null</c>.</summary>
	public async Task<RagSetting?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.RagSettings
			.Include(s => s.EmbeddingModel)
			.Include(s => s.ChatModel)
			.Include(s => s.SearchIndex)
			.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

	/// <summary>Zwraca domyślne ustawienia RAG wraz z modelami i indeksem lub <c>null</c>.</summary>
	public async Task<RagSetting?> GetDefaultAsync(CancellationToken cancellationToken = default)
		=> await _context.RagSettings
			.Include(s => s.EmbeddingModel)
			.Include(s => s.ChatModel)
			.Include(s => s.SearchIndex)
			.Where(x => x.IsDefault)
			.FirstOrDefaultAsync(cancellationToken);

	/// <summary>Zwraca stronnicowaną listę ustawień RAG posortowanych według nazwy.</summary>
	public async Task<PagedResult<RagSetting>> GetAllAsync(
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var totalCount = await _context.RagSettings.CountAsync(cancellationToken);

		var items = await _context.RagSettings
			.Include(s => s.EmbeddingModel)
			.Include(s => s.ChatModel)
			.Include(s => s.SearchIndex)
			.OrderBy(x => x.Name)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<RagSetting>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca wszystkie ustawienia RAG posortowane według nazwy.</summary>
	public async Task<IReadOnlyList<RagSetting>> GetAllActiveAsync(CancellationToken cancellationToken = default)
		=> await _context.RagSettings
			.Include(s => s.EmbeddingModel)
			.Include(s => s.ChatModel)
			.Include(s => s.SearchIndex)
			.OrderBy(x => x.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Dodaje nowe ustawienia RAG do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<RagSetting> AddAsync(RagSetting settings, CancellationToken cancellationToken = default)
	{
		await _context.RagSettings.AddAsync(settings, cancellationToken);
		return settings;
	}

	/// <summary>Aktualizuje ustawienia RAG w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(RagSetting settings, CancellationToken cancellationToken = default)
	{
		_context.RagSettings.Update(settings);
		return Task.CompletedTask;
	}

	/// <summary>Usuwa ustawienia RAG o podanym identyfikatorze z bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var settings = await _context.RagSettings.FindAsync([id], cancellationToken);
		if (settings is not null)
			_context.RagSettings.Remove(settings);
	}

	/// <summary>Sprawdza, czy ustawienia RAG o podanej nazwie już istnieją w bazie danych.</summary>
	public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.RagSettings.AnyAsync(x => x.Name == name, cancellationToken);

	/// <summary>Sprawdza, czy ustawienia RAG o podanym identyfikatorze istnieją w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.RagSettings.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>
	/// Ustawia wskazane ustawienia RAG jako domyślne, jednocześnie cofając flagę domyślności
	/// wszystkim pozostałym (bez zapisu — wymagane SaveChanges).
	/// </summary>
	public async Task SetDefaultAsync(int settingsId, CancellationToken cancellationToken = default)
	{
		var allSettings = await _context.RagSettings.ToListAsync(cancellationToken);
		foreach (var setting in allSettings)
			setting.IsDefault = setting.Id == settingsId;
	}
}
