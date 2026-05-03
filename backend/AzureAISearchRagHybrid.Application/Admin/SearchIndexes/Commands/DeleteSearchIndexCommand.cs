using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Polecenie usunięcia indeksu wyszukiwania.
/// </summary>
public sealed record DeleteSearchIndexCommand(int Id) : IRequest<Result>;
