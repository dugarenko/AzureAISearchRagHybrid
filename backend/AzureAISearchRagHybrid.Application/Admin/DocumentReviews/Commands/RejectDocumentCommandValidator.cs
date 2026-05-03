using FluentValidation;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;

/// <summary>
/// Walidator polecenia <see cref="RejectDocumentCommand"/>.
/// Sprawdza, czy powód odrzucenia nie jest pusty i nie przekracza 1000 znaków.
/// </summary>
public sealed class RejectDocumentCommandValidator : AbstractValidator<RejectDocumentCommand>
{
	public RejectDocumentCommandValidator()
	{
		RuleFor(x => x.Reason)
			.NotEmpty()
			.MaximumLength(1000);
	}
}
