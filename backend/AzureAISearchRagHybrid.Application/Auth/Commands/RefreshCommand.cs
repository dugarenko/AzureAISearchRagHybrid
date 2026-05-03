using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Wymienia ważny refresh token na nową parę access token + refresh token.
/// Implementuje rotację tokenów z wykrywaniem kradzieży (token family detection).
/// </summary>
public sealed record RefreshCommand(string RefreshToken) : IRequest<Result<LoginResponse>>;
