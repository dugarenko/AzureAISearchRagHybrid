using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły indeksu wyszukiwania po ID.
/// </summary>
public sealed record GetSearchIndexByIdQuery(int Id) : IRequest<Result<SearchIndexDto>>;

/// <summary>
/// Obsługuje zapytanie <see cref="GetSearchIndexByIdQuery"/>.
/// Zwraca indeks wyszukiwania o podanym ID. Wymaga roli Admin.
/// </summary>
public sealed class GetSearchIndexByIdQueryHandler
	: IRequestHandler<GetSearchIndexByIdQuery, Result<SearchIndexDto>>
{
	private readonly ISearchIndexRepository _searchIndexes;
	private readonly ICurrentUserService _currentUser;

	public GetSearchIndexByIdQueryHandler(
		ISearchIndexRepository searchIndexes,
		ICurrentUserService currentUser)
	{
		_searchIndexes = searchIndexes;
		_currentUser = currentUser;
	}

	public async Task<Result<SearchIndexDto>> Handle(
		GetSearchIndexByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<SearchIndexDto>(Error.Forbidden);

		var entity = await _searchIndexes.GetByIdAsync(request.Id, cancellationToken);
		if (entity is null)
			return Result.Failure<SearchIndexDto>(
				Error.NotFound(nameof(SearchIndex), request.Id));

		return Result.Success(entity.ToDto());
	}
}
