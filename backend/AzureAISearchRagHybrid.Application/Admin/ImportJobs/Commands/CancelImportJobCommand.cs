using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;

/// <summary>
/// Polecenie anulowania uruchomionego zadania importu.
/// </summary>
public sealed record CancelImportJobCommand(int JobId) : IRequest<Result>;
