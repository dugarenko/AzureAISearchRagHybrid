using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;

/// <summary>
/// Zapytanie pobierające listę szablonow promptów (aktywnych lub wszystkich).
/// </summary>
public record GetPromptTemplatesQuery(bool OnlyActive = true) : IRequest<Result<IReadOnlyList<PromptTemplateDto>>>;
