using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="ImportJob"/> na DTO.
/// </summary>
[Mapper]
public static partial class ImportJobMapper
{
	[MapProperty(nameof(ImportJob.DataSource) + "." + nameof(DataSource.Name), nameof(ImportJobDto.DataSourceName))]
	[MapperIgnoreTarget(nameof(ImportJobDto.ProgressPercent))]
	[MapperIgnoreTarget(nameof(ImportJobDto.Items))]
	[MapperIgnoreSource(nameof(ImportJob.CreatedBy))]
	[MapperIgnoreSource(nameof(ImportJob.ModifiedAt))]
	[MapperIgnoreSource(nameof(ImportJob.ModifiedBy))]
	[MapperIgnoreSource(nameof(ImportJob.ImportJobItems))]
	private static partial ImportJobDto MapCore(this ImportJob entity);

	public static ImportJobDto ToDto(this ImportJob entity)
	{
		var dto = entity.MapCore();

		dto.ProgressPercent = entity.IsCompleted
			? 100
			: entity.TotalItems > 0
				? (int)Math.Round((entity.ProcessedItems + entity.SkippedItems) * 100.0 / entity.TotalItems)
				: 0;

		dto.Items = entity.ImportJobItems
			.Select(i => i.ToDto())
			.OrderBy(x => x.CreatedAt)
			.ToList();

		return dto;
	}
}
