using AzureAISearchRagHybrid.Application.Chat.DTOs;
using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.Conversations.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encje konwersacji na DTO.
/// </summary>
[Mapper]
public static partial class ConversationMapper
{
	// ── ConversationDto ───────────────────────────────────────────────────────

	[MapperIgnoreTarget(nameof(ConversationDto.MessageCount))]
	[MapperIgnoreSource(nameof(Conversation.UserId))]
	[MapperIgnoreSource(nameof(Conversation.SystemPromptOverride))]
	[MapperIgnoreSource(nameof(Conversation.IsDeleted))]
	[MapperIgnoreSource(nameof(Conversation.CreatedBy))]
	[MapperIgnoreSource(nameof(Conversation.ModifiedBy))]
	[MapperIgnoreSource(nameof(Conversation.ConversationMessages))]
	[MapperIgnoreSource(nameof(Conversation.User))]
	private static partial ConversationDto MapCore(this Conversation entity);

	public static ConversationDto ToDto(this Conversation entity)
	{
		var dto = entity.MapCore();
		dto.MessageCount = entity.ConversationMessages?.Count ?? 0;
		return dto;
	}

	// ── ConversationDetailDto ─────────────────────────────────────────────────

	[MapperIgnoreTarget(nameof(ConversationDetailDto.Messages))]
	[MapperIgnoreSource(nameof(Conversation.UserId))]
	[MapperIgnoreSource(nameof(Conversation.IsDeleted))]
	[MapperIgnoreSource(nameof(Conversation.CreatedBy))]
	[MapperIgnoreSource(nameof(Conversation.ModifiedBy))]
	[MapperIgnoreSource(nameof(Conversation.ConversationMessages))]
	[MapperIgnoreSource(nameof(Conversation.User))]
	private static partial ConversationDetailDto MapDetailCore(this Conversation entity);

	public static ConversationDetailDto ToDetailDto(this Conversation entity)
	{
		var dto = entity.MapDetailCore();
		dto.Messages = entity.ConversationMessages?
			.OrderBy(m => m.CreatedAt)
			.Select(m => m.ToConversationMessageDto())
			.ToList()
			?? [];
		return dto;
	}

	// ── ConversationMessageDto ────────────────────────────────────────────────

	[MapperIgnoreTarget(nameof(ConversationMessageDto.Sources))]
	[MapperIgnoreSource(nameof(ConversationMessage.ConversationId))]
	[MapperIgnoreSource(nameof(ConversationMessage.CreatedBy))]
	[MapperIgnoreSource(nameof(ConversationMessage.ModifiedAt))]
	[MapperIgnoreSource(nameof(ConversationMessage.ModifiedBy))]
	[MapperIgnoreSource(nameof(ConversationMessage.Conversation))]
	[MapperIgnoreSource(nameof(ConversationMessage.MessageSources))]
	private static partial ConversationMessageDto MapMessageCore(this ConversationMessage entity);

	public static ConversationMessageDto ToConversationMessageDto(this ConversationMessage entity)
	{
		var dto = entity.MapMessageCore();
		dto.Sources = entity.MessageSources
			.OrderByDescending(s => s.Score)
			.Select(s => s.ToDto())
			.ToList();
		return dto;
	}
}
