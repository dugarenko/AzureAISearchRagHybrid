using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;

/// <summary>
/// Zapytanie pobierające stronicowaną listę źródeł danych.
/// </summary>
public sealed record GetDataSourcesQuery(
	int Page = 1,
	int PageSize = 20,
	bool IncludeInactive = false) : IRequest<Result<PagedResult<DataSourceDto>>>;
