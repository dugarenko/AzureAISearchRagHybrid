using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Enums;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;

public sealed record GetReviewQueueQuery(
	int Page = 1,
	int PageSize = 20,
	DocumentUploadStatus Status = DocumentUploadStatus.AwaitingReview
) : IRequest<Result<PagedResult<DocumentReviewSummaryDto>>>;
