using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Polecenie utworzenia nowego modelu AI.
/// </summary>
public sealed record CreateAiModelCommand : IRequest<Result<AiModelDetailDto>>
{
	public string Name { get; init; } = string.Empty;
	public int TypeId { get; init; }
	public int SortOrder { get; init; }
	public bool IsActive { get; init; } = true;
}
