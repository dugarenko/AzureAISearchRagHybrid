using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;

/// <summary>
/// Zapytanie pobierające aktywne modele AI pogrupowane według typu.
/// </summary>
public record GetAiModelsQuery : IRequest<Result<AiModelsDto>>;
