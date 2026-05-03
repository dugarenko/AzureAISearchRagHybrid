using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Chat.Commands;

/// <summary>
/// Walidator polecenia <see cref="SendMessageCommand"/>.
/// Sprawdza poprawność identyfikatora konwersacji oraz maksymalną długość pytania.
/// </summary>
public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
	public SendMessageCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.ConversationId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_GreaterThan)]);

		RuleFor(x => x.Question)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(4000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_QuestionTooLong)]);
	}
}
