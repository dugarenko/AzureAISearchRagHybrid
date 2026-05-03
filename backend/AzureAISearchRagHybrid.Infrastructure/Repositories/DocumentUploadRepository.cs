using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium prześląnych dokumentów, zapewniające dostęp do rekordów przesłań
/// z filtrowaniem po użytkowniku, statusie i powiązanym dokumencie źródłowym.
/// </summary>
internal sealed class DocumentUploadRepository : BaseRepository, IDocumentUploadRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="DocumentUploadRepository"/>.
	/// </summary>
	public DocumentUploadRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca przesłany dokument o podanym identyfikatorze wraz z danymi użytkowników lub <c>null</c>.</summary>
	public async Task<DocumentUpload?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.DocumentUploads
			.Include(x => x.UploadedByUser)
			.Include(x => x.ReviewedByUser)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca stronnicowaną listę prześląnych dokumentów dla podanego użytkownika.</summary>
	public async Task<PagedResult<DocumentUpload>> GetByUserIdAsync(
		int userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var query = _context.DocumentUploads.Where(x => x.UploadedByUserId == userId);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<DocumentUpload>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca stronnicowaną listę prześląnych dokumentów o podanym statusie.</summary>
	public async Task<PagedResult<DocumentUpload>> GetByStatusAsync(
		DocumentUploadStatus status,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var query = _context.DocumentUploads
			.Include(x => x.UploadedByUser)
			.Where(x => x.Status == (int)status);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<DocumentUpload>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca przesłanie powiązane z podanym dokumentem źródłowym lub <c>null</c>.</summary>
	public async Task<DocumentUpload?> GetBySourceDocumentIdAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default)
		=> await _context.DocumentUploads
			.FirstOrDefaultAsync(x => x.SourceDocumentId == sourceDocumentId, cancellationToken);

	/// <summary>Dodaje nowy rekord prześląnia dokumentu do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<DocumentUpload> AddAsync(DocumentUpload upload, CancellationToken cancellationToken = default)
	{
		await _context.DocumentUploads.AddAsync(upload, cancellationToken);
		return upload;
	}

	/// <summary>Aktualizuje rekord prześląnia dokumentu w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(DocumentUpload upload, CancellationToken cancellationToken = default)
	{
		_context.DocumentUploads.Update(upload);
		return Task.CompletedTask;
	}
}
