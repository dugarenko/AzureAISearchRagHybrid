using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Polecenie utworzenia nowego źródła danych.
/// </summary>
public sealed record CreateDataSourceCommand(
	string Name,
	int DataSourceTypeId,
	string? Description = null,
	string? ConnectionString = null,
	string? Configuration = null) : IRequest<Result<DataSourceDto>>;
