using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Walidator polecenia <see cref="CreateAiModelCommand"/>.
/// </summary>
public sealed class CreateAiModelCommandValidator : AbstractValidator<CreateAiModelCommand>
{
	public CreateAiModelCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(100).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.TypeId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);

		RuleFor(x => x.SortOrder)
			.GreaterThanOrEqualTo(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);
	}
}
