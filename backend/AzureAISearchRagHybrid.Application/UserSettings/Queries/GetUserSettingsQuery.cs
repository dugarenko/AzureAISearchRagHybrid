using AzureAISearchRagHybrid.Application.UserSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.UserSettings.Queries;

/// <summary>
/// Zapytanie pobierające ustawienia wskazanego użytkownika.
/// </summary>
public record GetUserSettingsQuery(int UserId) : IRequest<Result<UserSettingsDto>>;
