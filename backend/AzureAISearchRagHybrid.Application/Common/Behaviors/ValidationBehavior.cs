using AzureAISearchRagHybrid.Core.Common;
using FluentValidation;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Common.Behaviors;

/// <summary>
/// Zachowanie potoku MediatR uruchamiające walidatory FluentValidation przed handlerem.
/// Zamiast rzucać wyjątkiem, zwraca <see cref="Result"/> z błędem walidacji (<see cref="ValidationError"/>).
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private readonly IEnumerable<IValidator<TRequest>> _validators;

	public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
	{
		_validators = validators;
	}

	public async Task<TResponse> Handle(
		TRequest request,
		RequestHandlerDelegate<TResponse> next,
		CancellationToken cancellationToken)
	{
		if (!_validators.Any())
			return await next();

		var context = new ValidationContext<TRequest>(request);

		var validationResults = await Task.WhenAll(
			_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

		var failures = validationResults
			.Where(r => r.Errors.Count != 0)
			.SelectMany(r => r.Errors)
			.Select(f => new ValidationFailure(f.PropertyName, f.ErrorMessage))
			.ToList();

		if (failures.Count == 0)
			return await next();

		var validationError = new ValidationError(failures);

		// If TResponse is Result<T>, return Result.Failure<T>(validationError)
		var responseType = typeof(TResponse);

		if (responseType == typeof(Result))
		{
			return (TResponse)(object)Result.Failure(validationError);
		}

		if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
		{
			var innerType = responseType.GetGenericArguments()[0];
			var failureMethod = typeof(Result)
				.GetMethods()
				.First(m => m.Name == nameof(Result.Failure) && m.IsGenericMethod)
				.MakeGenericMethod(innerType);

			return (TResponse)failureMethod.Invoke(null, [validationError])!;
		}

		// Fallback: throw a validation exception for non-Result responses
		var errorMessages = failures
			.Select(f => $"{f.PropertyName}: {f.ErrorMessage}")
			.ToList();

		throw new ValidationException(string.Join("; ", errorMessages));
	}
}
