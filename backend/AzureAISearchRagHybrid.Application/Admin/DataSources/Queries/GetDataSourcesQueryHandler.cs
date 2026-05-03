using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetDataSourcesQuery"/>.
/// Zwraca stronicowaną listę źródeł danych z liczbą dokumentów. Wymaga roli Admin.
/// </summary>
public sealed class GetDataSourcesQueryHandler
	: IRequestHandler<GetDataSourcesQuery, Result<PagedResult<DataSourceDto>>>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly ICurrentUserService _currentUser;

	public GetDataSourcesQueryHandler(IDataSourceRepository dataSources, ICurrentUserService currentUser)
	{
		_dataSources = dataSources;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<DataSourceDto>>> Handle(
		GetDataSourcesQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<PagedResult<DataSourceDto>>(Error.Forbidden);

		var paged = await _dataSources.GetAllAsync(
			request.Page,
			request.PageSize,
			request.IncludeInactive,
			cancellationToken);

		// Pobieramy liczbę dokumentów dla każdego źródła danych równolegle
		var countTasks = paged.Items
			.Select(ds => _dataSources.GetDocumentCountAsync(ds.Id, cancellationToken))
			.ToArray();

		var counts = await Task.WhenAll(countTasks);

		var countById = paged.Items
			.Select((ds, i) => (ds.Id, Count: counts[i]))
			.ToDictionary(x => x.Id, x => x.Count);

		var mapped = paged.Map(ds => ds.ToDto(countById.GetValueOrDefault(ds.Id)));

		return Result.Success(mapped);
	}
}
