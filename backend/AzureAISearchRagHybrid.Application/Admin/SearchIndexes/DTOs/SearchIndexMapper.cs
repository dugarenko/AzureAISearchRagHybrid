using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="SearchIndex"/> na DTO.
/// </summary>
[Mapper]
public static partial class SearchIndexMapper
{
	[MapperIgnoreSource(nameof(SearchIndex.CreatedBy))]
	[MapperIgnoreSource(nameof(SearchIndex.ModifiedBy))]
	[MapperIgnoreSource(nameof(SearchIndex.RagSettings))]
	public static partial SearchIndexDto ToDto(this SearchIndex entity);
}
