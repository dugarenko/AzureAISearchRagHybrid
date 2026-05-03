using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Polecenie aktywacji konta użytkownika na podstawie tokenu aktywacyjnego.
/// </summary>
public sealed record ActivateAccountCommand(string Token) : IRequest<Result>;
