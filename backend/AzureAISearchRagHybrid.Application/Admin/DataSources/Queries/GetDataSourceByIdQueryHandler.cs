using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetDataSourceByIdQuery"/>.
/// Zwraca szczegóły źródła danych o podanym ID. Wymaga roli Admin.
/// </summary>
public sealed class GetDataSourceByIdQueryHandler
	: IRequestHandler<GetDataSourceByIdQuery, Result<DataSourceDto>>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly ICurrentUserService _currentUser;

	public GetDataSourceByIdQueryHandler(IDataSourceRepository dataSources, ICurrentUserService currentUser)
	{
		_dataSources = dataSources;
		_currentUser = currentUser;
	}

	public async Task<Result<DataSourceDto>> Handle(
		GetDataSourceByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<DataSourceDto>(Error.Forbidden);

		var dataSource = await _dataSources.GetByIdAsync(request.Id, cancellationToken);

		if (dataSource is null || dataSource.IsDeleted)
			return Result.Failure<DataSourceDto>(Error.NotFound(nameof(DataSource), request.Id));

		return Result.Success(dataSource.ToDto());
	}
}
