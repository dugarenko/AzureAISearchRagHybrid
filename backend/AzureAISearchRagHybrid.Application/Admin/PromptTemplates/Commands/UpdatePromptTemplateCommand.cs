using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Polecenie aktualizacji istniejącego szablonu promptu.
/// </summary>
public record UpdatePromptTemplateCommand : IRequest<Result<PromptTemplateDto>>
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string? Description { get; init; }
	public string SystemPrompt { get; init; } = string.Empty;
	public string ContextTemplate { get; init; } = string.Empty;
	public bool IsDefault { get; init; }
	public bool IsActive { get; init; }
}
