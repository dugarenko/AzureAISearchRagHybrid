using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="DataSourceType"/> na DTO.
/// </summary>
[Mapper]
public static partial class DataSourceTypeMapper
{
	[MapperIgnoreSource(nameof(DataSourceType.DataSources))]
	[MapperIgnoreSource(nameof(DataSourceType.CreatedAt))]
	[MapperIgnoreSource(nameof(DataSourceType.CreatedBy))]
	[MapperIgnoreSource(nameof(DataSourceType.ModifiedAt))]
	[MapperIgnoreSource(nameof(DataSourceType.ModifiedBy))]
	public static partial DataSourceTypeDto ToDto(this DataSourceType entity);
}
