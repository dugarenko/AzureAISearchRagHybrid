using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="PromptTemplate"/> na DTO.
/// </summary>
[Mapper]
public static partial class PromptTemplateMapper
{
	[MapperIgnoreSource(nameof(PromptTemplate.CreatedBy))]
	[MapperIgnoreSource(nameof(PromptTemplate.ModifiedBy))]
	public static partial PromptTemplateDto ToDto(this PromptTemplate entity);
}
