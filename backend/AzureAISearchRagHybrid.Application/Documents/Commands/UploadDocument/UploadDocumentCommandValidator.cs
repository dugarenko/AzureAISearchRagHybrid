using AzureAISearchRagHybrid.Localization.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;

/// <summary>
/// Walidator polecenia <see cref="UploadDocumentCommand"/>.
/// Sprawdza rozmiar pliku, obsługiwany typ MIME oraz niepusteść treści.
/// </summary>
public sealed class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
	public UploadDocumentCommandValidator(IStringLocalizer<ValidationMessages> localizer)
	{
		RuleFor(x => x.FileName)
			.NotEmpty()
			.MaximumLength(500);

		RuleFor(x => x.FileSizeBytes)
			.GreaterThan(0)
			.LessThanOrEqualTo(AcceptedFileTypes.MaxFileSizeBytes)
			.WithMessage(_ => localizer[nameof(ValidationMessages.Validation_FileTooLarge),
				AcceptedFileTypes.MaxFileSizeBytes / 1024 / 1024]);

		RuleFor(x => x.ContentType)
			.NotEmpty()
			.Must(AcceptedFileTypes.IsSupported)
			.WithMessage(x => localizer[nameof(ValidationMessages.Validation_FileTypeNotSupported),
				x.ContentType, string.Join(", ", AcceptedFileTypes.Supported.Values)]);

		RuleFor(x => x.Content)
			.NotEmpty()
			.WithMessage(_ => localizer[nameof(ValidationMessages.Validation_FileEmpty)]);
	}
}
