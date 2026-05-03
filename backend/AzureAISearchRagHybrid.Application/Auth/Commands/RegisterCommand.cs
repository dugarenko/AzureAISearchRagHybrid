using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Polecenie rejestracji nowego konta użytkownika.
/// </summary>
public sealed record RegisterCommand(
	string Email,
	string Password,
	string FirstName,
	string LastName) : IRequest<Result<RegisterResponse>>;
