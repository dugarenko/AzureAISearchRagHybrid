using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Polecenie utworzenia nowej konfiguracji RAG.
/// </summary>
public sealed record CreateRagSettingsCommand : IRequest<Result<RagSettingsDto>>
{
	public string Name { get; init; } = string.Empty;
	public int ChunkSize { get; init; } = 800;
	public int ChunkOverlap { get; init; } = 100;
	public int TopK { get; init; } = 5;
	public decimal Temperature { get; init; } = 0.7m;
	public int MaxTokens { get; init; } = 2000;
	public int EmbeddingModelId { get; init; }
	public int ChatModelId { get; init; }
	public int SearchIndexId { get; init; }
	public bool IsDefault { get; init; }
}
