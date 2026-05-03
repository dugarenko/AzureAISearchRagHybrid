using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Users.Commands;

/// <summary>
/// Blokuje konto użytkownika, uniemożliwiając mu logowanie.
/// </summary>
public sealed record BlockUserCommand(int UserId) : IRequest<Result>;
