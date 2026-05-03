using AzureAISearchRagHybrid.Application.Admin.Diagnostics.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;

/// <summary>
/// Zapytanie pobierające aktualny stan diagnostyczny wszystkich komponentów systemu.
/// </summary>
public record GetDiagnosticsQuery : IRequest<Result<DiagnosticsDto>>;
