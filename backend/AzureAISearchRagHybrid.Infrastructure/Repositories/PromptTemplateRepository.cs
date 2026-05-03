using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium szablonów promptów, zapewniające dostęp do szablonów systemowych
/// używanych przez model językowy w procesie RAG.
/// </summary>
internal sealed class PromptTemplateRepository : BaseRepository, IPromptTemplateRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="PromptTemplateRepository"/>.
	/// </summary>
	public PromptTemplateRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca szablon promptu o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<PromptTemplate?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca szablon promptu o podanej nazwie lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<PromptTemplate?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

	/// <summary>Zwraca aktywny i domyślny szablon promptu lub <c>null</c> gdy nie został skonfigurowany.</summary>
	public async Task<PromptTemplate?> GetDefaultAsync(CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates
			.Where(x => x.IsDefault && x.IsActive)
			.FirstOrDefaultAsync(cancellationToken);

	/// <summary>Zwraca stronnicowaną listę szablonów promptów, opcjonalnie włączając nieaktywne.</summary>
	public async Task<PagedResult<PromptTemplate>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = _context.PromptTemplates.AsQueryable();

		if (!includeInactive)
			query = query.Where(x => x.IsActive);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(x => x.Name)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<PromptTemplate>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca wszystkie aktywne szablony promptów posortowane według nazwy.</summary>
	public async Task<IReadOnlyList<PromptTemplate>> GetActiveAsync(CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates
			.Where(x => x.IsActive)
			.OrderBy(x => x.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Dodaje nowy szablon promptu do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<PromptTemplate> AddAsync(PromptTemplate template, CancellationToken cancellationToken = default)
	{
		await _context.PromptTemplates.AddAsync(template, cancellationToken);
		return template;
	}

	/// <summary>Aktualizuje szablon promptu w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(PromptTemplate template, CancellationToken cancellationToken = default)
	{
		_context.PromptTemplates.Update(template);
		return Task.CompletedTask;
	}

	/// <summary>Dezaktywuje szablon promptu (miękkie usuwanie — cofa flagi <c>IsActive</c> i <c>IsDefault</c>).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var template = await _context.PromptTemplates.FindAsync([id], cancellationToken);
		if (template is not null)
		{
			template.IsActive = false;
			template.IsDefault = false;
			_context.PromptTemplates.Update(template);
		}
	}

	/// <summary>Sprawdza, czy szablon promptu o podanej nazwie już istnieje w bazie danych.</summary>
	public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates.AnyAsync(x => x.Name == name, cancellationToken);

	/// <summary>Sprawdza, czy szablon promptu o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.PromptTemplates.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>
	/// Ustawia wskazany szablon promptu jako domyślny, jednocześnie cofając flagę domyślności
	/// wszystkim pozostałym (bez zapisu — wymagane SaveChanges).
	/// </summary>
	public async Task SetDefaultAsync(int templateId, CancellationToken cancellationToken = default)
	{
		var allTemplates = await _context.PromptTemplates.ToListAsync(cancellationToken);
		foreach (var template in allTemplates)
			template.IsDefault = template.Id == templateId;
	}
}
