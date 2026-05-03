using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Polecenie usunięcia źródła danych.
/// </summary>
public sealed record DeleteDataSourceCommand(int Id) : IRequest<Result>;
