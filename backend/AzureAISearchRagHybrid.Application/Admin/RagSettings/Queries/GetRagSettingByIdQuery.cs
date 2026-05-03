using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły konfiguracji RAG po ID.
/// </summary>
public sealed record GetRagSettingByIdQuery(int Id) : IRequest<Result<RagSettingsDto>>;
