using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;

/// <summary>
/// Zapytanie pobierające pełne szczegóły dokumentu do recenzji, włącznie z surowym tekstem.
/// </summary>
public sealed record GetReviewDetailQuery(int Id) : IRequest<Result<DocumentReviewDetailDto>>;
