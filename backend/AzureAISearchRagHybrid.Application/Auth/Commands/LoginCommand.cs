using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Polecenie logowania użytkownika na podstawie adresu e-mail i hasła.
/// </summary>
public sealed record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;
