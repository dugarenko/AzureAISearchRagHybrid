using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;

/// <summary>
/// Polecenie zatwierdzenia przesłanego dokumentu i przypisania go do wskazanego źródła danych.
/// </summary>
public sealed record ApproveDocumentCommand(int Id, int DataSourceId) : IRequest<Result>;
