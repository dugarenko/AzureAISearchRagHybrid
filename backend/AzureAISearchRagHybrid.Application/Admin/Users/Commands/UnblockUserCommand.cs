using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Users.Commands;

/// <summary>
/// Odblokowuje wcześniej zablokowane konto użytkownika.
/// </summary>
public sealed record UnblockUserCommand(int UserId) : IRequest<Result>;
