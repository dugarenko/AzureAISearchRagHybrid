using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Walidator polecenia <see cref="LoginCommand"/>.
/// Sprawdza poprawność adresu e-mail oraz minimalną długość hasła.
/// </summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
	public LoginCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.EmailAddress().WithMessage(x => localizer[nameof(ValidationMessages.Validation_EmailInvalid)]);

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MinimumLength(6).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MinLength)]);
	}
}
