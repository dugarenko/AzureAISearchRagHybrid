using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="RagSetting"/> na DTO.
/// </summary>
[Mapper]
public static partial class RagSettingsMapper
{
	[MapProperty(nameof(RagSetting.EmbeddingModel) + "." + nameof(AiModel.Name), nameof(RagSettingsDto.EmbeddingModelName))]
	[MapProperty(nameof(RagSetting.ChatModel) + "." + nameof(AiModel.Name), nameof(RagSettingsDto.ChatModelName))]
	[MapProperty(nameof(RagSetting.SearchIndex) + "." + nameof(SearchIndex.Name), nameof(RagSettingsDto.SearchIndexName))]
	[MapperIgnoreSource(nameof(RagSetting.CreatedBy))]
	[MapperIgnoreSource(nameof(RagSetting.ModifiedBy))]
	public static partial RagSettingsDto ToDto(this RagSetting entity);

	private static string NullToEmpty(string? value) => value ?? string.Empty;
}
