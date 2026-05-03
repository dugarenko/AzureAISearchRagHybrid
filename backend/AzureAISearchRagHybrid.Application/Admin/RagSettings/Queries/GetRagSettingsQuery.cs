using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;

/// <summary>
/// Zapytanie pobierające listę aktywnych konfiguracji RAG.
/// </summary>
public record GetRagSettingsQuery : IRequest<Result<IReadOnlyList<RagSettingsDto>>>;
