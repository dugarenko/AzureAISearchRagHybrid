using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Api.Controllers;

/// <summary>
/// Bazowy kontroler API – udostępnia wspólne usługi (Mediator, lokalizacja)
/// oraz metody pomocnicze do mapowania wyników na odpowiedzi HTTP.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
	private IMediator? _mediator;
	private IStringLocalizer<SharedResources>? _localizer;
	private IStringLocalizer<ApiMessages>? _apiLocalizer;

	protected IMediator Mediator =>
		_mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

	protected IStringLocalizer<SharedResources> Localizer =>
		_localizer ??= HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();

	protected IStringLocalizer<ApiMessages> ApiLocalizer =>
		_apiLocalizer ??= HttpContext.RequestServices.GetRequiredService<IStringLocalizer<ApiMessages>>();

	/// <summary>
	/// Mapuje wynik operacji na odpowiedź HTTP: 200 OK z wartością lub błąd.
	/// </summary>
	protected IActionResult HandleResult<T>(Result<T> result)
	{
		if (result.IsSuccess)
			return Ok(result.Value);

		return MapErrorToResponse(result.Error);
	}

	/// <summary>
	/// Mapuje wynik operacji na odpowiedź HTTP: 204 No Content lub błąd.
	/// </summary>
	protected IActionResult HandleResult(Result result)
	{
		if (result.IsSuccess)
			return NoContent();

		return MapErrorToResponse(result.Error);
	}

	/// <summary>
	/// Mapuje wynik tworzenia zasobu na odpowiedź HTTP: 201 Created z lokalizacją lub błąd.
	/// </summary>
	protected IActionResult HandleCreatedResult<T>(Result<T> result, string actionName, object? routeValues = null)
	{
		if (result.IsSuccess)
			return CreatedAtAction(actionName, routeValues, result.Value);

		return MapErrorToResponse(result.Error);
	}

	private IActionResult MapErrorToResponse(Error error)
	{
		return error.Type switch
		{
			ErrorType.NotFound => NotFound(new ProblemDetails
			{
				Status = StatusCodes.Status404NotFound,
				Title = Localizer[nameof(SharedResources.Title_NotFound)],
				Detail = error.Message,
				Extensions = { ["errorCode"] = error.Code }
			}),

			ErrorType.Unauthorized => Unauthorized(new ProblemDetails
			{
				Status = StatusCodes.Status401Unauthorized,
				Title = Localizer[nameof(SharedResources.Title_Unauthorized)],
				Detail = error.Message,
				Extensions = { ["errorCode"] = error.Code }
			}),

			ErrorType.Conflict => Conflict(new ProblemDetails
			{
				Status = StatusCodes.Status409Conflict,
				Title = Localizer[nameof(SharedResources.Title_Conflict)],
				Detail = error.Message,
				Extensions = { ["errorCode"] = error.Code }
			}),

			ErrorType.Validation => HandleValidationError(error),

			_ => StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
			{
				Status = StatusCodes.Status500InternalServerError,
				Title = Localizer[nameof(SharedResources.Title_InternalServerError)],
				Detail = error.Message,
				Extensions = { ["errorCode"] = error.Code }
			})
		};
	}

	private IActionResult HandleValidationError(Error error)
	{
		if (error is ValidationError validationError)
		{
			var validationProblem = new ValidationProblemDetails();
			foreach (var failure in validationError.Failures)
			{
				if (validationProblem.Errors.ContainsKey(failure.PropertyName))
				{
					var existing = validationProblem.Errors[failure.PropertyName];
					validationProblem.Errors[failure.PropertyName] = existing.Append(failure.ErrorMessage).ToArray();
				}
				else
				{
					validationProblem.Errors[failure.PropertyName] = new[] { failure.ErrorMessage };
				}
			}
			validationProblem.Status = StatusCodes.Status400BadRequest;
			validationProblem.Title = Localizer[nameof(SharedResources.Title_ValidationFailed)];
			return BadRequest(validationProblem);
		}

		return BadRequest(new ProblemDetails
		{
			Status = StatusCodes.Status400BadRequest,
			Title = Localizer[nameof(SharedResources.Title_BadRequest)],
			Detail = error.Message,
			Extensions = { ["errorCode"] = error.Code }
		});
	}
}
