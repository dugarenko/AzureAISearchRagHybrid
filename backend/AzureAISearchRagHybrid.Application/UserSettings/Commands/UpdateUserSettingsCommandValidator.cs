using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.UserSettings.Commands;

/// <summary>
/// Walidator polecenia <see cref="UpdateUserSettingsCommand"/>.
/// </summary>
public sealed class UpdateUserSettingsCommandValidator : AbstractValidator<UpdateUserSettingsCommand>
{
	public UpdateUserSettingsCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.UserId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_GreaterThan)]);

		RuleFor(x => x.DefaultConversationTitle)
			.MaximumLength(200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)])
			.When(x => x.DefaultConversationTitle is not null);

		RuleFor(x => x.MaxMessagesInView)
			.InclusiveBetween(10, 200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);
	}
}
