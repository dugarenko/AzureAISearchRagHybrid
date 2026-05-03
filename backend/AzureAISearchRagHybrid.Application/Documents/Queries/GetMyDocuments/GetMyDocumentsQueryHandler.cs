using AzureAISearchRagHybrid.Application.Documents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;

/// <summary>
/// Obsługuje zapytanie <see cref="GetMyDocumentsQuery"/>.
/// Zwraca stronicowaną listę dokumentów przesłanych przez zalogowanego użytkownika.
/// </summary>
public sealed class GetMyDocumentsQueryHandler
	: IRequestHandler<GetMyDocumentsQuery, Result<PagedResult<DocumentUploadDto>>>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ICurrentUserService _currentUser;

	public GetMyDocumentsQueryHandler(
		IDocumentUploadRepository uploads,
		ICurrentUserService currentUser)
	{
		_uploads = uploads;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<DocumentUploadDto>>> Handle(
		GetMyDocumentsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
			return Result.Failure<PagedResult<DocumentUploadDto>>(Error.Unauthorized);

		var paged = await _uploads.GetByUserIdAsync(
			_currentUser.UserId.Value,
			request.Page,
			request.PageSize,
			cancellationToken);

		var dtos = new PagedResult<DocumentUploadDto>(
			paged.Items.Select(x => x.ToDto()).ToList(),
			paged.TotalCount,
			paged.Page,
			paged.PageSize);

		return Result.Success(dtos);
	}
}
