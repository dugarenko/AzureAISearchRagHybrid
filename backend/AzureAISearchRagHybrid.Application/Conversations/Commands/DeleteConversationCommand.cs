using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Polecenie miękkiego usunięcia konwersacji.
/// Operacja dozwolona tylko dla właściciela lub administratora.
/// </summary>
public sealed record DeleteConversationCommand(int ConversationId) : IRequest<Result>;
