using AzureAISearchRagHybrid.Application.UserSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.UserSettings.Commands;

/// <summary>
/// Polecenie aktualizacji ustawień użytkownika.
/// </summary>
public record UpdateUserSettingsCommand : IRequest<Result<UserSettingsDto>>
{
	public int UserId { get; init; }
	public string? DefaultConversationTitle { get; init; }
	public int MaxMessagesInView { get; init; }
}
