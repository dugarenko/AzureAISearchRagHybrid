using AzureAISearchRagHybrid.Application.Admin.ImportJobs.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;

/// <summary>
/// Polecenie uruchomienia nowego zadania importu dla wskazanego źródła danych.
/// </summary>
public sealed record StartImportJobCommand(int DataSourceId) : IRequest<Result<ImportJobDto>>;
