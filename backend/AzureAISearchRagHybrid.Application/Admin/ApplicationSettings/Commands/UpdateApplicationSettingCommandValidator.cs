using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;

/// <summary>
/// Walidator polecenia <see cref="UpdateApplicationSettingCommand"/>.
/// Sprawdza wyłącznie ogólne ograniczenia pola Value — walidacja zależna od ValueType
/// odbywa się w handlerze, gdzie znany jest typ ustawienia.
/// </summary>
public sealed class UpdateApplicationSettingCommandValidator
	: AbstractValidator<UpdateApplicationSettingCommand>
{
	public UpdateApplicationSettingCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Value)
			.NotNull().WithMessage(_ => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(500).WithMessage(_ => localizer[nameof(ValidationMessages.Validation_MaxLength)]);
	}
}
