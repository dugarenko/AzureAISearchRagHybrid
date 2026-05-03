using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium konwersacji, zapewniające dostęp do historii czatu użytkowników
/// oraz wiadomości i powiązanych źródeł odpowiedzi.
/// </summary>
internal sealed class ConversationRepository : BaseRepository, IConversationRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="ConversationRepository"/>.
	/// </summary>
	public ConversationRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca konwersację o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<Conversation?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Conversations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca konwersację wraz z wiadomościami i źródłami lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<Conversation?> GetWithMessagesAsync(int conversationId, CancellationToken cancellationToken = default)
		=> await _context.Conversations
			.Include(x => x.ConversationMessages)
			.ThenInclude(m => m.MessageSources)
			.FirstOrDefaultAsync(x => x.Id == conversationId, cancellationToken);

	/// <summary>Zwraca stronicowana listę konwersacji użytkownika, posortowanych od najnowszej.</summary>
	public async Task<PagedResult<Conversation>> GetByUserIdAsync(
		int userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var query = _context.Conversations
			.Where(x => x.UserId == userId && !x.IsDeleted);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<Conversation>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca wszystkie nieusunięte konwersacje, posortowane od najnowszej.</summary>
	public async Task<IReadOnlyList<Conversation>> GetAllAsync(CancellationToken cancellationToken = default)
		=> await _context.Conversations
			.Where(x => !x.IsDeleted)
			.OrderByDescending(x => x.CreatedAt)
			.ToListAsync(cancellationToken);

	/// <summary>Dodaje nową konwersację do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<Conversation> AddAsync(Conversation conversation, CancellationToken cancellationToken = default)
	{
		await _context.Conversations.AddAsync(conversation, cancellationToken);
		return conversation;
	}

	/// <summary>Aktualizuje konwersację w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(Conversation conversation, CancellationToken cancellationToken = default)
	{
		_context.Conversations.Update(conversation);
		return Task.CompletedTask;
	}

	/// <summary>Oznacza konwersację jako usuniętą (miękkie usuwanie).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var conversation = await _context.Conversations
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

		if (conversation is not null)
		{
			conversation.IsDeleted = true;
			_context.Conversations.Update(conversation);
		}
	}

	/// <summary>Zwraca liczbę aktywnych (nieusuniętych) konwersacji danego użytkownika.</summary>
	public async Task<int> CountByUserIdAsync(int userId, CancellationToken cancellationToken = default)
		=> await _context.Conversations
			.Where(x => x.UserId == userId && !x.IsDeleted)
			.CountAsync(cancellationToken);

	/// <summary>Sprawdza, czy konwersacja o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.Conversations.AnyAsync(x => x.Id == id, cancellationToken);
}
