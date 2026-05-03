using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetReviewQueueQuery"/>.
/// Zwraca stronicowaną kolejkę dokumentów oczekujących na recenzję. Wymaga roli Admin.
/// </summary>
public sealed class GetReviewQueueQueryHandler
	: IRequestHandler<GetReviewQueueQuery, Result<PagedResult<DocumentReviewSummaryDto>>>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ICurrentUserService _currentUser;

	public GetReviewQueueQueryHandler(
		IDocumentUploadRepository uploads,
		ICurrentUserService currentUser)
	{
		_uploads = uploads;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<DocumentReviewSummaryDto>>> Handle(
		GetReviewQueueQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<PagedResult<DocumentReviewSummaryDto>>(Error.Forbidden);

		var paged = await _uploads.GetByStatusAsync(
			request.Status,
			request.Page,
			request.PageSize,
			cancellationToken);

		var dtos = new PagedResult<DocumentReviewSummaryDto>(
			paged.Items.Select(x => x.ToSummaryDto()).ToList(),
			paged.TotalCount,
			paged.Page,
			paged.PageSize);

		return Result.Success(dtos);
	}
}
