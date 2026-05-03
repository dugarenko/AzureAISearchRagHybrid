using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;

/// <summary>
/// Zapytanie pobierające listę wszystkich indeksów wyszukiwania.
/// </summary>
public sealed record GetSearchIndexesQuery : IRequest<Result<IReadOnlyList<SearchIndexDto>>>;

/// <summary>
/// Obsługuje zapytanie <see cref="GetSearchIndexesQuery"/>.
/// Zwraca listę wszystkich indeksów wyszukiwania. Wymaga roli Admin.
/// </summary>
public sealed class GetSearchIndexesQueryHandler
	: IRequestHandler<GetSearchIndexesQuery, Result<IReadOnlyList<SearchIndexDto>>>
{
	private readonly ISearchIndexRepository _searchIndexes;
	private readonly ICurrentUserService _currentUser;

	public GetSearchIndexesQueryHandler(
		ISearchIndexRepository searchIndexes,
		ICurrentUserService currentUser)
	{
		_searchIndexes = searchIndexes;
		_currentUser = currentUser;
	}

	public async Task<Result<IReadOnlyList<SearchIndexDto>>> Handle(
		GetSearchIndexesQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<IReadOnlyList<SearchIndexDto>>(Error.Forbidden);

		var items = await _searchIndexes.GetAllAsync(cancellationToken);
		return Result.Success<IReadOnlyList<SearchIndexDto>>(
			items.Select(x => x.ToDto()).ToList());
	}
}
