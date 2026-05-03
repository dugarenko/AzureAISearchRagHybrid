using AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.Queries;

/// <summary>
/// Zapytanie pobierające listę aktywnych typów źródeł danych.
/// </summary>
public record GetDataSourceTypesQuery : IRequest<Result<IReadOnlyList<DataSourceTypeDto>>>;
