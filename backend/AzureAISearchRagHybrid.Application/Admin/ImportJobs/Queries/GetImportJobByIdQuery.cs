using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły zadania importu wraz z jego elementami.
/// </summary>
public sealed record GetImportJobByIdQuery(int JobId) : IRequest<Result<ImportJobDto>>;
