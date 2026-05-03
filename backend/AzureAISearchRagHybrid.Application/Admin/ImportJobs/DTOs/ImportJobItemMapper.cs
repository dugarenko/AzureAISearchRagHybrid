using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="ImportJobItem"/> na DTO.
/// </summary>
[Mapper]
public static partial class ImportJobItemMapper
{
	[MapperIgnoreTarget(nameof(ImportJobItemDto.Title))]
	[MapperIgnoreSource(nameof(ImportJobItem.ImportJobId))]
	[MapperIgnoreSource(nameof(ImportJobItem.CreatedBy))]
	[MapperIgnoreSource(nameof(ImportJobItem.ModifiedAt))]
	[MapperIgnoreSource(nameof(ImportJobItem.ModifiedBy))]
	[MapperIgnoreSource(nameof(ImportJobItem.ImportJob))]
	[MapperIgnoreSource(nameof(ImportJobItem.SourceDocument))]
	private static partial ImportJobItemDto MapCore(this ImportJobItem entity);

	public static ImportJobItemDto ToDto(this ImportJobItem entity)
	{
		var dto = entity.MapCore();
		dto.Title = entity.SourceDocument?.Title ?? entity.ExternalId;
		return dto;
	}
}
