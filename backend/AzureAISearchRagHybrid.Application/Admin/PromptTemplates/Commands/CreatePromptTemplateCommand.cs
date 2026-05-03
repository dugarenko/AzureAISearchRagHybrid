using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Polecenie utworzenia nowego szablonu promptu.
/// </summary>
public sealed record CreatePromptTemplateCommand : IRequest<Result<PromptTemplateDto>>
{
	public string Name { get; init; } = string.Empty;
	public string? Description { get; init; }
	public string SystemPrompt { get; init; } = string.Empty;
	public string ContextTemplate { get; init; } = string.Empty;
	public bool IsDefault { get; init; }
}
