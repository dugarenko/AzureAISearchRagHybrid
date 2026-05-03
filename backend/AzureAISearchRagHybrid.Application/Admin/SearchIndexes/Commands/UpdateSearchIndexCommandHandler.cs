using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateSearchIndexCommand"/>.
/// Aktualizuje indeks wyszukiwania w bazie danych i w Azure Search. Wymaga roli Admin.
/// </summary>
public sealed class UpdateSearchIndexCommandHandler
	: IRequestHandler<UpdateSearchIndexCommand, Result<SearchIndexDto>>
{
	private readonly ISearchIndexRepository _searchIndexes;
	private readonly ICurrentUserService _currentUser;
	private readonly ISearchService _searchService;

	public UpdateSearchIndexCommandHandler(
		ISearchIndexRepository searchIndexes,
		ICurrentUserService currentUser,
		ISearchService searchService)
	{
		_searchIndexes = searchIndexes;
		_currentUser = currentUser;
		_searchService = searchService;
	}

	public async Task<Result<SearchIndexDto>> Handle(
		UpdateSearchIndexCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<SearchIndexDto>(Error.Forbidden);
		}

		var entity = await _searchIndexes.GetByIdAsync(request.Id, cancellationToken);
		if (entity is null)
		{
			return Result.Failure<SearchIndexDto>(
				Error.NotFound(nameof(SearchIndex), request.Id));
		}

		if (!string.Equals(entity.Name, request.Name, StringComparison.OrdinalIgnoreCase))
		{
			var nameExists = await _searchIndexes.NameExistsAsync(request.Name, request.Id, cancellationToken);
			if (nameExists)
			{
				return Result.Failure<SearchIndexDto>(
					Error.AlreadyExists(nameof(SearchIndex), request.Name));
			}
		}

		entity.Name = request.Name.Trim();
		entity.SortOrder = request.SortOrder;
		entity.IsActive = request.IsActive;
		entity.IndexSchema = request.IndexSchema;
		entity.ModifiedAt = DateTime.UtcNow;
		entity.ModifiedBy = _currentUser.Email ?? "system";

		await _searchIndexes.UpdateAsync(entity, cancellationToken);
		await _searchIndexes.SaveChangesAsync(cancellationToken);

		var ensureResult = await _searchService.CreateIndexAsync(entity.IndexSchema, cancellationToken);
		if (ensureResult.IsFailure)
			return Result.Failure<SearchIndexDto>(ensureResult.Error);

		return Result.Success(entity.ToDto());
	}
}
