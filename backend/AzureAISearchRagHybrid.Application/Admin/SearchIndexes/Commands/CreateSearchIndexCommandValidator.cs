using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Walidator polecenia <see cref="CreateSearchIndexCommand"/>.
/// </summary>
public sealed class CreateSearchIndexCommandValidator : AbstractValidator<CreateSearchIndexCommand>
{
	public CreateSearchIndexCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.SortOrder)
			.GreaterThanOrEqualTo(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);
	}
}
