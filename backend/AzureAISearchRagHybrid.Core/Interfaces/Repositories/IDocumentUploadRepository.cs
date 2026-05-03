using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium przesłanych przez użytkowników dokumentów (<see cref="DocumentUpload"/>).
/// </summary>
public interface IDocumentUploadRepository : IRepository
{
	/// <summary>Zwraca przesłanie dokumentu po identyfikatorze lub null.</summary>
	Task<DocumentUpload?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę przesłań dokumentu dla danego użytkownika.</summary>
	Task<PagedResult<DocumentUpload>> GetByUserIdAsync(
		int userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę przesłań dokumentu o danym statusie.</summary>
	Task<PagedResult<DocumentUpload>> GetByStatusAsync(
		DocumentUploadStatus status,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca przesłanie powiązane z danym dokumentem źródłowym lub null.</summary>
	Task<DocumentUpload?> GetBySourceDocumentIdAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowe przesłanie dokumentu.</summary>
	Task<DocumentUpload> AddAsync(DocumentUpload upload, CancellationToken cancellationToken = default);

	/// <summary>Aktualizuje przesłanie dokumentu.</summary>
	Task UpdateAsync(DocumentUpload upload, CancellationToken cancellationToken = default);
}
