using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Polecenie usunięcia konfiguracji RAG.
/// </summary>
public sealed record DeleteRagSettingsCommand(int Id) : IRequest<Result>;
