using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Core.Common;

public enum ErrorType
{
	/// <summary>Błąd walidacji danych wejściowych.</summary>
	Validation = 0,
	/// <summary>Zasob nie został znaleziony.</summary>
	NotFound = 1,
	/// <summary>Brak uprawnień do wykonania operacji.</summary>
	Unauthorized = 2,
	/// <summary>Konflikt danych (np. duplikat).</summary>
	Conflict = 3,
	/// <summary>Wewnętrzny błąd serwera.</summary>
	Internal = 4,
	/// <summary>Błąd zewnętrznej usługi.</summary>
	ExternalService = 5
}

/// <summary>
/// Reprezentuje błąd domenowy lub aplikacyjny z typowanym kodem i komunikatem.
/// </summary>
public class Error : IEquatable<Error>
{
	protected static readonly IStringLocalizer<ErrorMessages> errLocalizer = StaticLocalizer.For<ErrorMessages>();

	public string Code { get; }
	public string Message { get; }
	public ErrorType Type { get; }

	public Error(string code, string message, ErrorType type)
	{
		Code = code;
		Message = message;
		Type = type;
	}

	public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Internal);

	// Generic errors
	public static readonly Error NullValue = new(
		"General.NullValue",
		errLocalizer[nameof(ErrorMessages.Error_NullValue)].Value,
		ErrorType.Validation);

	public static readonly Error Unauthorized = new(
		"General.Unauthorized",
		errLocalizer[nameof(ErrorMessages.Exception_Unauthorized)].Value,
		ErrorType.Unauthorized);

	public static readonly Error Forbidden = new(
		"General.Forbidden",
		errLocalizer[nameof(ErrorMessages.Error_Forbidden)].Value,
		ErrorType.Unauthorized);

	public static readonly Error InternalServerError = new(
		"General.InternalServerError",
		errLocalizer[nameof(ErrorMessages.Error_InternalServerError)].Value,
		ErrorType.Internal);

	// NotFound factory
	public static Error NotFound(string entityName, object id) => new(
		$"{entityName}.NotFound",
		errLocalizer.GetString(nameof(ErrorMessages.Exception_NotFoundById), entityName, id).Value,
		ErrorType.NotFound);

	public static Error NotFoundByName(string entityName, string name) => new(
		$"{entityName}.NotFound",
		errLocalizer.GetString(nameof(ErrorMessages.Exception_NotFoundByName), entityName, name).Value,
		ErrorType.NotFound);

	// Conflict factory
	public static Error AlreadyExists(string entityName, string identifier) => new(
		$"{entityName}.AlreadyExists",
		errLocalizer.GetString(nameof(ErrorMessages.Exception_AlreadyExists), entityName, identifier).Value,
		ErrorType.Conflict);

	// Validation factory
	public static Error ValidationFailed(string message) => new(
		"Validation.Failed",
		message,
		ErrorType.Validation);

	// External service factory
	public static Error ExternalServiceError(string serviceName, string message) => new(
		$"{serviceName}.Error",
		errLocalizer.GetString(nameof(ErrorMessages.Error_ExternalServiceError), serviceName, message).Value,
		ErrorType.ExternalService);

	public static Error ExternalServiceTimeout(string serviceName) => new(
		$"{serviceName}.Timeout",
		errLocalizer.GetString(nameof(ErrorMessages.Error_ExternalServiceTimeout), serviceName).Value,
		ErrorType.ExternalService);

	public bool Equals(Error? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;
		return Code == other.Code && Type == other.Type;
	}

	public override bool Equals(object? obj) => obj is Error error && Equals(error);

	public override int GetHashCode() => HashCode.Combine(Code, Type);

	public static bool operator ==(Error? left, Error? right) =>
		left is null ? right is null : left.Equals(right);

	public static bool operator !=(Error? left, Error? right) => !(left == right);

	public override string ToString() => $"[{Type}] {Code}: {Message}";
}
