using AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetDataSourceTypesQuery"/>.
/// Zwraca listę aktywnych typów źródeł danych.
/// </summary>
public sealed class GetDataSourceTypesQueryHandler
	: IRequestHandler<GetDataSourceTypesQuery, Result<IReadOnlyList<DataSourceTypeDto>>>
{
	private readonly IDataSourceTypeRepository _repo;

	public GetDataSourceTypesQueryHandler(IDataSourceTypeRepository repo)
		=> _repo = repo;

	public async Task<Result<IReadOnlyList<DataSourceTypeDto>>> Handle(
		GetDataSourceTypesQuery request,
		CancellationToken cancellationToken)
	{
		var types = await _repo.GetAllActiveAsync(cancellationToken);
		return Result.Success<IReadOnlyList<DataSourceTypeDto>>(
			types.Select(x => x.ToDto()).ToList());
	}
}
