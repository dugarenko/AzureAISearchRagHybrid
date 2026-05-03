using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Walidator polecenia <see cref="RegisterCommand"/>.
/// Sprawdza poprawność danych rejestracyjnych: imię, nazwisko, e-mail i hasło.
/// </summary>
public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
	public RegisterCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.FirstName)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(100).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.LastName)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(100).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.Email)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.EmailAddress().WithMessage(x => localizer[nameof(ValidationMessages.Validation_EmailInvalid)])
			.MaximumLength(256).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MinimumLength(6).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MinLength)])
			.MaximumLength(100).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);
	}
}
