using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Polecenie aktualizacji istniejącego modelu AI.
/// </summary>
public sealed record UpdateAiModelCommand : IRequest<Result<AiModelDetailDto>>
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public int TypeId { get; init; }
	public int SortOrder { get; init; }
	public bool IsActive { get; init; }
}
