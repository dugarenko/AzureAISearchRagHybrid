using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Walidator polecenia <see cref="UpdateAiModelCommand"/>.
/// </summary>
public sealed class UpdateAiModelCommandValidator : AbstractValidator<UpdateAiModelCommand>
{
	public UpdateAiModelCommandValidator(IStringLocalizer<ValidationMessages> localizer)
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
