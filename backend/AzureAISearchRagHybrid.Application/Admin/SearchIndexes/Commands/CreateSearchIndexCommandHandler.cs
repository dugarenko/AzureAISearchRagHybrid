using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreateSearchIndexCommand"/>.
/// Tworzy nowy indeks wyszukiwania w bazie danych i w Azure Search. Wymaga roli Admin.
/// </summary>
public sealed class CreateSearchIndexCommandHandler
	: IRequestHandler<CreateSearchIndexCommand, Result<SearchIndexDto>>
{
	private readonly ISearchIndexRepository _searchIndexes;
	private readonly ICurrentUserService _currentUser;
	private readonly ISearchService _searchService;

	public CreateSearchIndexCommandHandler(
		ISearchIndexRepository searchIndexes,
		ICurrentUserService currentUser,
		ISearchService searchService)
	{
		_searchIndexes = searchIndexes;
		_currentUser = currentUser;
		_searchService = searchService;
	}

	public async Task<Result<SearchIndexDto>> Handle(
		CreateSearchIndexCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<SearchIndexDto>(Error.Forbidden);
		}

		var nameExists = await _searchIndexes.NameExistsAsync(request.Name, cancellationToken);
		if (nameExists)
		{
			return Result.Failure<SearchIndexDto>(
				Error.AlreadyExists(nameof(SearchIndex), request.Name));
		}

		var entity = new SearchIndex
		{
			Name = request.Name.Trim(),
			IsActive = request.IsActive,
			SortOrder = request.SortOrder,
			IndexSchema = request.IndexSchema,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = _currentUser.Email ?? "system"
		};

		var created = await _searchIndexes.AddAsync(entity, cancellationToken);
		await _searchIndexes.SaveChangesAsync(cancellationToken);

		var ensureResult = await _searchService.CreateIndexAsync(created.IndexSchema, cancellationToken);
		if (ensureResult.IsFailure)
			return Result.Failure<SearchIndexDto>(ensureResult.Error);

		return Result.Success(created.ToDto());
	}
}
