using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Common.Exceptions;

/// <summary>
/// Wyjątek bazowy dla błędów warstwy aplikacji, które nie są błędami walidacji domenowej.
/// </summary>
public class ApplicationException : Exception
{
	public string ErrorCode { get; }

	public ApplicationException(string errorCode, string message)
		: base(message)
	{
		ErrorCode = errorCode;
	}

	public ApplicationException(string errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		ErrorCode = errorCode;
	}
}

/// <summary>
/// Thrown when a requested resource is not found.
/// </summary>
public class NotFoundException : ApplicationException
{
	public NotFoundException(string entityName, object id, IStringLocalizer<ErrorMessages> localizer)
		: base($"{entityName}.NotFound",
			   localizer[nameof(ErrorMessages.Exception_NotFoundById), entityName, id.ToString() ?? string.Empty])
	{
	}

	public NotFoundException(string entityName, string identifier, IStringLocalizer<ErrorMessages> localizer)
		: base($"{entityName}.NotFound",
			   localizer[nameof(ErrorMessages.Exception_NotFoundByName), entityName, identifier])
	{
	}
}

/// <summary>
/// Thrown when the current user is not authorized to perform an action.
/// </summary>
public class UnauthorizedException : ApplicationException
{
	public UnauthorizedException(IStringLocalizer<ErrorMessages> localizer)
		: base("General.Unauthorized", localizer[nameof(ErrorMessages.Exception_Unauthorized)])
	{
	}

	public UnauthorizedException(string message)
		: base("General.Unauthorized", message)
	{
	}
}

/// <summary>
/// Thrown when an entity conflicts with existing state (e.g. duplicate name).
/// </summary>
public class ConflictException : ApplicationException
{
	public ConflictException(string entityName, string identifier, IStringLocalizer<ErrorMessages> localizer)
		: base($"{entityName}.AlreadyExists",
			   localizer[nameof(ErrorMessages.Exception_AlreadyExists), entityName, identifier])
	{
	}
}
