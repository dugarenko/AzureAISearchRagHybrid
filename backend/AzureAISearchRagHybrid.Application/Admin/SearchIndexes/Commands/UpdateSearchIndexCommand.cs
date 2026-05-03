using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Polecenie aktualizacji indeksu wyszukiwania.
/// </summary>
public sealed record UpdateSearchIndexCommand : IRequest<Result<SearchIndexDto>>
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public int SortOrder { get; init; }
	public bool IsActive { get; init; }
	public string IndexSchema { get; init; } = "{}";
}
