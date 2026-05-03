using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Walidator polecenia <see cref="ActivateAccountCommand"/>.
/// Sprawdza, czy token aktywacyjny nie jest pusty.
/// </summary>
public sealed class ActivateAccountCommandValidator : AbstractValidator<ActivateAccountCommand>
{
	public ActivateAccountCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Token)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);
	}
}
