using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="DeleteSearchIndexCommand"/>.
/// Usuwa indeks z bazy danych oraz z usługi Azure AI Search. Wymaga roli Admin.
/// </summary>
public sealed class DeleteSearchIndexCommandHandler : IRequestHandler<DeleteSearchIndexCommand, Result>
{
	private readonly ISearchIndexRepository _searchIndexes;
	private readonly ICurrentUserService _currentUser;
	private readonly ISearchService _searchService;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public DeleteSearchIndexCommandHandler(
		ISearchIndexRepository searchIndexes,
		ICurrentUserService currentUser,
		ISearchService searchService,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_searchIndexes = searchIndexes;
		_currentUser = currentUser;
		_searchService = searchService;
		_localizer = localizer;
	}

	public async Task<Result> Handle(DeleteSearchIndexCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var entity = await _searchIndexes.GetByIdAsync(request.Id, cancellationToken);
		if (entity is null)
		{
			return Result.Failure(Error.NotFound(nameof(SearchIndex), request.Id));
		}

		var isUsed = await _searchIndexes.IsUsedByRagSettingsAsync(request.Id, cancellationToken);
		if (isUsed)
		{
			return Result.Failure(Error.ValidationFailed(
				_localizer[nameof(ErrorMessages.SearchIndex_UsedByRagSettings)]));
		}

		var deleteAzureResult = await _searchService.DeleteIndexAsync(entity.Name, cancellationToken);
		if (deleteAzureResult.IsFailure)
		{
			return deleteAzureResult;
		}

		await _searchIndexes.DeleteAsync(request.Id, cancellationToken);
		await _searchIndexes.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
