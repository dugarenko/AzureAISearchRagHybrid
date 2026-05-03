using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;

/// <summary>
/// Polecenie odrzucenia przesłanego dokumentu z podaniem powodu.
/// </summary>
public sealed record RejectDocumentCommand(int Id, string Reason) : IRequest<Result>;
