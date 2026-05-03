using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Chat.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="MessageSource"/> na DTO.
/// </summary>
[Mapper]
public static partial class MessageSourceMapper
{
	[MapperIgnoreTarget(nameof(MessageSourceDto.Category))]
	[MapperIgnoreTarget(nameof(MessageSourceDto.Language))]
	[MapperIgnoreSource(nameof(MessageSource.ConversationMessageId))]
	[MapperIgnoreSource(nameof(MessageSource.SourceDocumentId))]
	[MapperIgnoreSource(nameof(MessageSource.CreatedAt))]
	[MapperIgnoreSource(nameof(MessageSource.CreatedBy))]
	[MapperIgnoreSource(nameof(MessageSource.ModifiedAt))]
	[MapperIgnoreSource(nameof(MessageSource.ModifiedBy))]
	[MapperIgnoreSource(nameof(MessageSource.ConversationMessage))]
	[MapperIgnoreSource(nameof(MessageSource.SourceDocument))]
	public static partial MessageSourceDto ToDto(this MessageSource entity);

	private static string NullToEmpty(string? value) => value ?? string.Empty;

	private static double ToDouble(decimal value) => (double)value;
}
