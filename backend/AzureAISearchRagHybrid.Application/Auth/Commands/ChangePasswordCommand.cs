using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Polecenie zmiany hasła zalogowanego użytkownika.
/// </summary>
public sealed record ChangePasswordCommand(int UserId, string CurrentPassword, string NewPassword) : IRequest<Result>;
