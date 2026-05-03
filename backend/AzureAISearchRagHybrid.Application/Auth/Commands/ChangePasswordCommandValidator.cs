using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Walidator polecenia <see cref="ChangePasswordCommand"/>.
/// </summary>
public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
	public ChangePasswordCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.CurrentPassword)
			.NotEmpty().WithMessage(_ => localizer[nameof(ValidationMessages.Validation_Required)]);

		RuleFor(x => x.NewPassword)
			.NotEmpty().WithMessage(_ => localizer[nameof(ValidationMessages.Validation_Required)])
			.MinimumLength(8).WithMessage(_ => localizer[nameof(ValidationMessages.Validation_PasswordTooShort)])
			.Matches(@"(?=.*[A-Z])(?=.*[a-z])(?=.*\d)").WithMessage(_ => localizer[nameof(ValidationMessages.Validation_PasswordComplexity)]);
	}
}
