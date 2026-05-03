using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły szablonu promptu po ID.
/// </summary>
public record GetPromptTemplateByIdQuery(int TemplateId) : IRequest<Result<PromptTemplateDto>>;
