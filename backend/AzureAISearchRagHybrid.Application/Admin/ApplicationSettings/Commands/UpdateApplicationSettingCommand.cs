using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;

/// <summary>
/// Polecenie aktualizacji wartości ustawienia aplikacji.
/// </summary>
public sealed record UpdateApplicationSettingCommand : IRequest<Result<ApplicationSettingDto>>
{
	public int Id { get; init; }
	public string Value { get; init; } = string.Empty;
}
