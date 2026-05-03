using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium modeli AI, zapewniające dostęp do danych modeli językowych i embeddingowych
/// przechowywanych w bazie danych.
/// </summary>
internal sealed class AiModelsRepository : BaseRepository, IAiModelsRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="AiModelsRepository"/>.
	/// </summary>
	public AiModelsRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca wszystkie aktywne modele AI wraz z typem, posortowane według typu, kolejności i nazwy.</summary>
	public async Task<IReadOnlyList<AiModel>> GetAllActiveWithTypeAsync(CancellationToken cancellationToken = default)
		=> await _context.AiModels
			.Include(m => m.Type)
			.Where(m => m.IsActive)
			.OrderBy(m => m.Type.Name)
			.ThenBy(m => m.SortOrder)
			.ThenBy(m => m.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca wszystkie modele AI wraz z typem, posortowane według typu, kolejności i nazwy.</summary>
	public async Task<IReadOnlyList<AiModel>> GetAllWithTypeAsync(CancellationToken cancellationToken = default)
		=> await _context.AiModels
			.Include(m => m.Type)
			.OrderBy(m => m.Type.Name)
			.ThenBy(m => m.SortOrder)
			.ThenBy(m => m.Name)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca model AI o podanym identyfikatorze wraz z typem, lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<AiModel?> GetByIdWithTypeAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.AiModels
			.Include(m => m.Type)
			.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

	/// <summary>Sprawdza, czy model o podanej nazwie już istnieje w obrębie danego typu.</summary>
	public async Task<bool> NameExistsInTypeAsync(string name, int typeId, CancellationToken cancellationToken = default)
		=> await _context.AiModels.AnyAsync(m => m.Name == name && m.TypeId == typeId, cancellationToken);

	/// <summary>Sprawdza, czy model o podanej nazwie już istnieje w obrębie danego typu, pomijając wskazany rekord (walidacja przy edycji).</summary>
	public async Task<bool> NameExistsInTypeAsync(string name, int typeId, int excludeId, CancellationToken cancellationToken = default)
		=> await _context.AiModels.AnyAsync(m => m.Name == name && m.TypeId == typeId && m.Id != excludeId, cancellationToken);

	/// <summary>Sprawdza, czy model AI o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.AiModels.AnyAsync(m => m.Id == id, cancellationToken);

	/// <summary>Sprawdza, czy model AI jest używany przez którekolwiek ustawienia RAG.</summary>
	public async Task<bool> IsUsedByRagSettingsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.RagSettings.AnyAsync(r => r.EmbeddingModelId == id || r.ChatModelId == id, cancellationToken);

	/// <summary>Dodaje nowy model AI do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<AiModel> AddAsync(AiModel model, CancellationToken cancellationToken = default)
	{
		await _context.AiModels.AddAsync(model, cancellationToken);
		return model;
	}

	/// <summary>Aktualizuje dane istniejącego modelu AI w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(AiModel model, CancellationToken cancellationToken = default)
	{
		_context.AiModels.Update(model);
		return Task.CompletedTask;
	}

	/// <summary>Usuwa model AI o podanym identyfikatorze z bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var model = await _context.AiModels.FindAsync([id], cancellationToken);
		if (model is not null)
			_context.AiModels.Remove(model);
	}
}
