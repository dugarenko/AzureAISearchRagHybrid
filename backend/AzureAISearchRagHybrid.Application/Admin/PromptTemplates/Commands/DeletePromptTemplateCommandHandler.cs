using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="DeletePromptTemplateCommand"/>.
/// Usuwa szablon promptu, o ile nie jest oznaczony jako domyślny. Wymaga roli Admin.
/// </summary>
public sealed class DeletePromptTemplateCommandHandler : IRequestHandler<DeletePromptTemplateCommand, Result>
{
	private readonly IPromptTemplateRepository _promptTemplates;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public DeletePromptTemplateCommandHandler(
		IPromptTemplateRepository promptTemplates,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_promptTemplates = promptTemplates;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(
		DeletePromptTemplateCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var template = await _promptTemplates.GetByIdAsync(request.Id, cancellationToken);

		if (template is null)
		{
			return Result.Failure(Error.NotFound(nameof(PromptTemplate), request.Id));
		}

		if (template.IsDefault)
		{
			return Result.Failure(new Error(
				nameof(ErrorMessages.PromptTemplate_IsDefault).Replace("_", "."),
				_localizer[nameof(ErrorMessages.PromptTemplate_IsDefault)],
				ErrorType.Validation));
		}

		await _promptTemplates.DeleteAsync(request.Id, cancellationToken);
		await _promptTemplates.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
