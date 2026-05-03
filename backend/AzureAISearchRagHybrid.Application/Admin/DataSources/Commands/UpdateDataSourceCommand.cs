using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Polecenie aktualizacji istniejącego źródła danych.
/// </summary>
public sealed record UpdateDataSourceCommand(
	int Id,
	string Name,
	int DataSourceTypeId,
	string? Description,
	string? ConnectionString,
	string? Configuration,
	bool IsActive) : IRequest<Result<DataSourceDto>>;
