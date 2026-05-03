using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Walidator polecenia <see cref="UpdateRagSettingsCommand"/>.
/// Sprawdza zakresy parametrów RAG (rozmiar chunków, temperatura, TopK itp.).
/// </summary>
public sealed class UpdateRagSettingsCommandValidator : AbstractValidator<UpdateRagSettingsCommand>
{
	public UpdateRagSettingsCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)])
			.MaximumLength(200).WithMessage(x => localizer[nameof(ValidationMessages.Validation_MaxLength)]);

		RuleFor(x => x.ChunkSize)
			.InclusiveBetween(100, 4000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);

		RuleFor(x => x.ChunkOverlap)
			.InclusiveBetween(0, 500).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)])
			.Must((cmd, overlap) => overlap < cmd.ChunkSize)
				.WithMessage(x => localizer[nameof(ValidationMessages.Validation_ChunkOverlapLessThanChunkSize)]);

		RuleFor(x => x.TopK)
			.InclusiveBetween(1, 20).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);

		RuleFor(x => x.Temperature)
			.InclusiveBetween(0.0m, 2.0m).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);

		RuleFor(x => x.MaxTokens)
			.InclusiveBetween(100, 16000).WithMessage(x => localizer[nameof(ValidationMessages.Validation_InvalidRange)]);

		RuleFor(x => x.EmbeddingModelId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);

		RuleFor(x => x.ChatModelId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);

		RuleFor(x => x.SearchIndexId)
			.GreaterThan(0).WithMessage(x => localizer[nameof(ValidationMessages.Validation_Required)]);
	}
}
