using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Documents.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="DocumentUpload"/> na DTO.
/// </summary>
[Mapper]
public static partial class DocumentUploadMapper
{
	[MapProperty(nameof(DocumentUpload.Status), nameof(DocumentUploadDto.StatusCode))]
	[MapperIgnoreTarget(nameof(DocumentUploadDto.Status))]
	[MapperIgnoreSource(nameof(DocumentUpload.UploadedByUserId))]
	[MapperIgnoreSource(nameof(DocumentUpload.RawContent))]
	[MapperIgnoreSource(nameof(DocumentUpload.ReviewedByUserId))]
	[MapperIgnoreSource(nameof(DocumentUpload.CreatedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedAt))]
	[MapperIgnoreSource(nameof(DocumentUpload.ModifiedBy))]
	[MapperIgnoreSource(nameof(DocumentUpload.ReviewedByUser))]
	[MapperIgnoreSource(nameof(DocumentUpload.SourceDocument))]
	[MapperIgnoreSource(nameof(DocumentUpload.UploadedByUser))]
	private static partial DocumentUploadDto MapCore(this DocumentUpload entity);

	public static DocumentUploadDto ToDto(this DocumentUpload entity)
	{
		var dto = entity.MapCore();
		dto.Status = ((DocumentUploadStatus)entity.Status).ToString();
		return dto;
	}
}
