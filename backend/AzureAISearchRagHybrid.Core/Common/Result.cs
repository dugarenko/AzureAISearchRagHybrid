using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;

namespace AzureAISearchRagHybrid.Core.Common;

/// <summary>
/// Reprezentuje wynik operacji, która nie zwraca wartości.
/// </summary>
public class Result
{
	protected static readonly Microsoft.Extensions.Localization.IStringLocalizer<ErrorMessages> _localizer
		= StaticLocalizer.For<ErrorMessages>();

	protected Result(bool isSuccess, Error error)
	{
		if (isSuccess && error != Error.None)
			throw new InvalidOperationException(_localizer[nameof(ErrorMessages.Result_SuccessCannotHaveError)].Value);

		if (!isSuccess && error == Error.None)
			throw new InvalidOperationException(_localizer[nameof(ErrorMessages.Result_FailureMustHaveError)].Value);

		IsSuccess = isSuccess;
		Error = error;
	}

	public bool IsSuccess { get; }
	public bool IsFailure => !IsSuccess;
	public Error Error { get; }

	public static Result Success() => new(true, Error.None);
	public static Result Failure(Error error) => new(false, error);

	public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);
	public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);

	/// <summary>
	/// Łączy wiele wyników i zwraca pierwszy błąd lub sukces, jeśli wszystkie się powiodły.
	/// </summary>
	public static Result Combine(params Result[] results)
	{
		foreach (var result in results)
		{
			if (result.IsFailure)
				return result;
		}
		return Success();
	}
}

/// <summary>
/// Reprezentuje wynik operacji, która zwraca wartość typu <typeparamref name="TValue"/>.
/// </summary>
/// <typeparam name="TValue">Typ zwracanej wartości.</typeparam>
public sealed class Result<TValue> : Result
{
	private readonly TValue? _value;

	internal Result(TValue? value, bool isSuccess, Error error)
		: base(isSuccess, error)
	{
		_value = value;
	}

	/// <summary>
	/// Pobiera wartość. Rzuca <see cref="InvalidOperationException"/> gdy wynik jest błędem.
	/// </summary>
	public TValue Value => IsSuccess
		? _value!
		: throw new InvalidOperationException(_localizer[nameof(ErrorMessages.Result_ValueAccessOnFailure)].Value);

	/// <summary>
	/// Pobiera wartość lub domyślny typ, gdy wynik jest błędem.
	/// </summary>
	public TValue? ValueOrDefault => _value;

	public static implicit operator Result<TValue>(TValue value) =>
		value is not null
			? Success(value)
			: Failure<TValue>(Error.NullValue);

	/// <summary>
	/// Mapuje wartość pomyślnego wyniku na nowy typ.
	/// </summary>
	public Result<TOut> Map<TOut>(Func<TValue, TOut> mapper)
	{
		if (IsFailure)
			return Result.Failure<TOut>(Error);

		return Result.Success(mapper(Value));
	}

	/// <summary>
	/// Wykonuje akcję na wartości pomyślnego wyniku.
	/// </summary>
	public Result<TValue> OnSuccess(Action<TValue> action)
	{
		if (IsSuccess)
			action(Value);

		return this;
	}

	/// <summary>
	/// Executes an action when the result is a failure.
	/// </summary>
	public Result<TValue> OnFailure(Action<Error> action)
	{
		if (IsFailure)
			action(Error);

		return this;
	}
}
