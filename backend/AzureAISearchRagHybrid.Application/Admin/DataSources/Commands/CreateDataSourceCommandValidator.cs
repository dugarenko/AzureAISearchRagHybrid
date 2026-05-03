using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Walidator polecenia <see cref="CreateDataSourceCommand"/>.
/// </summary>
public sealed class CreateDataSourceCommandValidator : AbstractValidator<CreateDataSourceCommand>
{
	public CreateDataSourceCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.DataSourceTypeId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);

		RuleFor(x => x.Description)
			.MaximumLength(1000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)])
			.When(x => x.Description is not null);

		RuleFor(x => x.ConnectionString)
			.MaximumLength(2000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)])
			.When(x => x.ConnectionString is not null);
	}
}
