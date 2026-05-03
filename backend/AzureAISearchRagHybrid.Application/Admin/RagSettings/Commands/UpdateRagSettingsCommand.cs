using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Polecenie aktualizacji istniejącej konfiguracji RAG.
/// </summary>
public record UpdateRagSettingsCommand : IRequest<Result<RagSettingsDto>>
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public int ChunkSize { get; init; }
	public int ChunkOverlap { get; init; }
	public int TopK { get; init; }
	public decimal Temperature { get; init; }
	public int MaxTokens { get; init; }
	public int EmbeddingModelId { get; init; }
	public int ChatModelId { get; init; }
	public int SearchIndexId { get; init; }
	public bool IsDefault { get; init; }
}
