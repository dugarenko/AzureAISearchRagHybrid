using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Polecenie utworzenia nowego indeksu wyszukiwania.
/// </summary>
public sealed record CreateSearchIndexCommand : IRequest<Result<SearchIndexDto>>
{
	public string Name { get; init; } = string.Empty;
	public int SortOrder { get; init; }
	public bool IsActive { get; init; } = true;
	public string IndexSchema { get; init; } = "{}";
}
