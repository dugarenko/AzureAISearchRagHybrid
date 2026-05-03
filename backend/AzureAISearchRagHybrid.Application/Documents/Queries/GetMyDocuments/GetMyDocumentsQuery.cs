using AzureAISearchRagHybrid.Application.Documents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;

/// <summary>
/// Zapytanie pobierające stronicowaną listę dokumentów przesłanych przez zalogowanego użytkownika.
/// </summary>
public sealed record GetMyDocumentsQuery(
	int Page = 1,
	int PageSize = 20
) : IRequest<Result<PagedResult<DocumentUploadDto>>>;
