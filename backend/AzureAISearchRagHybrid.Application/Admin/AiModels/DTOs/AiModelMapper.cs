using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="AiModel"/> na DTO.
/// </summary>
[Mapper]
public static partial class AiModelMapper
{
	[MapProperty(nameof(AiModel.Type) + "." + nameof(AiModelType.Name), nameof(AiModelDetailDto.TypeName))]
	[MapperIgnoreSource(nameof(AiModel.RagSettingChatModels))]
	[MapperIgnoreSource(nameof(AiModel.RagSettingEmbeddingModels))]
	[MapperIgnoreSource(nameof(AiModel.CreatedBy))]
	[MapperIgnoreSource(nameof(AiModel.ModifiedAt))]
	[MapperIgnoreSource(nameof(AiModel.ModifiedBy))]
	public static partial AiModelDetailDto ToDetailDto(this AiModel entity);

	[MapperIgnoreSource(nameof(AiModel.IsActive))]
	[MapperIgnoreSource(nameof(AiModel.SortOrder))]
	[MapperIgnoreSource(nameof(AiModel.CreatedAt))]
	[MapperIgnoreSource(nameof(AiModel.CreatedBy))]
	[MapperIgnoreSource(nameof(AiModel.ModifiedAt))]
	[MapperIgnoreSource(nameof(AiModel.ModifiedBy))]
	[MapperIgnoreSource(nameof(AiModel.TypeId))]
	[MapperIgnoreSource(nameof(AiModel.RagSettingChatModels))]
	[MapperIgnoreSource(nameof(AiModel.RagSettingEmbeddingModels))]
	[MapperIgnoreSource(nameof(AiModel.Type))]
	public static partial AiModelItemDto ToItemDto(this AiModel entity);
}
