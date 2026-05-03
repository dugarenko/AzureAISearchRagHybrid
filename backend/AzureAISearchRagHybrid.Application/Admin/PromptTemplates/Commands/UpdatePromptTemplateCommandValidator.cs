using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Walidator polecenia <see cref="UpdatePromptTemplateCommand"/>.
/// </summary>
public sealed class UpdatePromptTemplateCommandValidator : AbstractValidator<UpdatePromptTemplateCommand>
{
	public UpdatePromptTemplateCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Id)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_GreaterThan)]);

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
