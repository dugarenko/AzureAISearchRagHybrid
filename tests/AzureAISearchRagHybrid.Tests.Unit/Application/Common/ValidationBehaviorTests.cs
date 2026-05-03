using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

// Simple test request types
public sealed record ValidRequest(string Value) : IRequest<Result<string>>;
public sealed record NonResultRequest(string Value) : IRequest<string>;

public partial class ValidationBehaviorTests
{
	// MediatR 12+ delegate: Func<CancellationToken, Task<TResponse>>
	private static RequestHandlerDelegate<TResponse> NextReturning<TResponse>(TResponse value)
		=> _ => Task.FromResult(value);

}
