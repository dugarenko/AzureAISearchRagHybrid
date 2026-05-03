using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="DocumentUpload"/> na DTO recenzji.
/// </summary>
[Mapper]
public static partial class DocumentReviewMapper
{
	// ── Summary ──────────────────────────────────────────────────────────────

	[MapProperty(nameof(DocumentUpload.Status), nameof(DocumentReviewSummaryDto.StatusCode))]
	[MapProperty(nameof(DocumentUpload.UploadedByUser) + "." + nameof(User.Email), nameof(DocumentReviewSummaryDto.UploadedByEmail))]
	[MapperIgnoreTarget(nameof(DocumentReviewSummaryDto.Status))]
	[MapperIgnoreSource(nameof(DocumentUpload.RawContent))]
	[MapperIgnoreSource(nameof(DocumentUpload.RejectionReason))]
	[MapperIgnoreSource(nameof(DocumentUpload.ReviewedByUserId))]
	[MapperIgnoreSource(nameof(DocumentUpload.ReviewedAt))]
	[MapperIgnoreSource(nameof(DocumentUpload.SourceDocumentId))]
	[MapperIgnoreSource(nameof(DocumentUpload.CreatedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedAt))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.ReviewedByUser))]
	[MapperIgnoreSource(nameof(DocumentUpload.SourceDocument))]
	private static partial DocumentReviewSummaryDto MapSummaryCore(this DocumentUpload entity);

	public static DocumentReviewSummaryDto ToSummaryDto(this DocumentUpload entity)
	{
		var dto = entity.MapSummaryCore();
		dto.Status = ((DocumentUploadStatus)entity.Status).ToString();
		return dto;
	}

	// ── Detail ───────────────────────────────────────────────────────────────

	[MapProperty(nameof(DocumentUpload.Status), nameof(DocumentReviewDetailDto.StatusCode))]
	[MapProperty(nameof(DocumentUpload.UploadedByUser) + "." + nameof(User.Email), nameof(DocumentReviewDetailDto.UploadedByEmail))]
	[MapProperty(nameof(DocumentUpload.ReviewedByUser) + "." + nameof(User.Email), nameof(DocumentReviewDetailDto.ReviewedByEmail))]
	[MapperIgnoreTarget(nameof(DocumentReviewDetailDto.Status))]
	[MapperIgnoreSource(nameof(DocumentUpload.CreatedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedAt))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.SourceDocument))]
	private static partial DocumentReviewDetailDto MapDetailCore(this DocumentUpload entity);

	public static DocumentReviewDetailDto ToDetailDto(this DocumentUpload entity)
	{
		var dto = entity.MapDetailCore();
		dto.Status = ((DocumentUploadStatus)entity.Status).ToString();
		return dto;
	}

	private static string NullToEmpty(string? value) => value ?? string.Empty;
}
