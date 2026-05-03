using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetReviewDetailQuery"/>.
/// Zwraca pełne szczegóły dokumentu do recenzji. Wymaga roli Admin.
/// </summary>
public sealed class GetReviewDetailQueryHandler
	: IRequestHandler<GetReviewDetailQuery, Result<DocumentReviewDetailDto>>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ICurrentUserService _currentUser;

	public GetReviewDetailQueryHandler(
		IDocumentUploadRepository uploads,
		ICurrentUserService currentUser)
	{
		_uploads = uploads;
		_currentUser = currentUser;
	}

	public async Task<Result<DocumentReviewDetailDto>> Handle(
		GetReviewDetailQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<DocumentReviewDetailDto>(Error.Forbidden);

		var upload = await _uploads.GetByIdAsync(request.Id, cancellationToken);
		if (upload is null)
			return Result.Failure<DocumentReviewDetailDto>(
				Error.NotFound(nameof(DocumentUpload), request.Id));

		return Result.Success(upload.ToDetailDto());
	}
}
