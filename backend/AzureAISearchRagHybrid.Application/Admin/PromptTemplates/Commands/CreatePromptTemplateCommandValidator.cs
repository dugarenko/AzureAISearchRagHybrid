using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Walidator polecenia <see cref="CreatePromptTemplateCommand"/>.
/// </summary>
public sealed class CreatePromptTemplateCommandValidator : AbstractValidator<CreatePromptTemplateCommand>
{
	public CreatePromptTemplateCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.Description)
			.MaximumLength(1000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)])
			.When(x => x.Description is not null);

		RuleFor(x => x.SystemPrompt)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(10000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.ContextTemplate)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(10000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);
	}
}
