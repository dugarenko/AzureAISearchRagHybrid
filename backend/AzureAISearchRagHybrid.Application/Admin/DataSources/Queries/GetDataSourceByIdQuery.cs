using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły pojedynczego źródła danych.
/// </summary>
public sealed record GetDataSourceByIdQuery(int Id) : IRequest<Result<DataSourceDto>>;
