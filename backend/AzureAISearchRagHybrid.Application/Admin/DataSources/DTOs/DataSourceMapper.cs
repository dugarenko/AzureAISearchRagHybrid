using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="DataSource"/> na DTO.
/// </summary>
[Mapper]
public static partial class DataSourceMapper
{
	[MapProperty(nameof(DataSource.DataSourceType) + "." + nameof(DataSourceType.Name), nameof(DataSourceDto.DataSourceTypeName))]
	[MapProperty(nameof(DataSource.DataSourceType) + "." + nameof(DataSourceType.DisplayName), nameof(DataSourceDto.DataSourceTypeDisplayName))]
	[MapperIgnoreSource(nameof(DataSource.ConnectionStringEncrypted))]
	[MapperIgnoreSource(nameof(DataSource.Configuration))]
	[MapperIgnoreSource(nameof(DataSource.IsDeleted))]
	[MapperIgnoreSource(nameof(DataSource.CreatedBy))]
	[MapperIgnoreSource(nameof(DataSource.ModifiedBy))]
	[MapperIgnoreSource(nameof(DataSource.ImportJobs))]
	[MapperIgnoreSource(nameof(DataSource.SourceDocuments))]
	[MapperIgnoreTarget(nameof(DataSourceDto.DocumentCount))]
	private static partial DataSourceDto MapCore(this DataSource entity);

	public static DataSourceDto ToDto(this DataSource entity, int documentCount = 0)
	{
		var dto = entity.MapCore();
		dto.DocumentCount = documentCount;
		return dto;
	}

	private static string NullToEmpty(string? value) => value ?? string.Empty;
}
