using AzureAISearchRagHybrid.Localization.Resources;

namespace AzureAISearchRagHybrid.Core.Common;

/// <summary>
/// Reprezentuje pojedynczy błąd walidacji dla określonej właściwości.
/// </summary>
public sealed record ValidationFailure(string PropertyName, string ErrorMessage);

/// <summary>
/// Reprezentuje błąd walidacji agregujący wiele instancji <see cref="ValidationFailure"/>.
/// </summary>
public sealed class ValidationError : Error
{
	public IReadOnlyList<ValidationFailure> Failures { get; }

	public ValidationError(IReadOnlyList<ValidationFailure> failures)
		: base(
			nameof(ErrorMessages.ValidationError_DefaultMessage).Replace("_", "."),
			errLocalizer[nameof(ErrorMessages.ValidationError_DefaultMessage)].Value,
			ErrorType.Validation)
	{
		Failures = failures ?? throw new ArgumentNullException(nameof(failures));
	}

	public ValidationError(string propertyName, string errorMessage)
		: this(new[] { new ValidationFailure(propertyName, errorMessage) })
	{
	}

	/// <summary>
	/// Creates a <see cref="ValidationError"/> from a dictionary of property-to-messages.
	/// </summary>
	public static ValidationError FromDictionary(IDictionary<string, IEnumerable<string>> errors)
	{
		var failures = errors
			.SelectMany(kvp => kvp.Value.Select(msg => new ValidationFailure(kvp.Key, msg)))
			.ToList();

		return new ValidationError(failures);
	}

	/// <summary>
	/// Creates a <see cref="Result{T}"/> failure wrapping this <see cref="ValidationError"/>.
	/// </summary>
	public Result<T> ToFailureResult<T>() => Result.Failure<T>(this);

	/// <summary>
	/// Creates a <see cref="Result"/> failure wrapping this <see cref="ValidationError"/>.
	/// </summary>
	public Result ToFailureResult() => Result.Failure(this);

	public override string ToString() =>
		$"ValidationError: {string.Join("; ", Failures.Select(f => $"{f.PropertyName}: {f.ErrorMessage}"))}";
}
