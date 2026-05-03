using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateDataSourceCommand"/>.
/// Weryfikuje unikalność nazwy i aktualizuje źródło danych. Wymaga roli Admin.
/// </summary>
public sealed class UpdateDataSourceCommandHandler
	: IRequestHandler<UpdateDataSourceCommand, Result<DataSourceDto>>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly IDataSourceTypeRepository _dataSourceTypes;
	private readonly ICurrentUserService _currentUser;

	public UpdateDataSourceCommandHandler(
		IDataSourceRepository dataSources,
		IDataSourceTypeRepository dataSourceTypes,
		ICurrentUserService currentUser)
	{
		_dataSources = dataSources;
		_dataSourceTypes = dataSourceTypes;
		_currentUser = currentUser;
	}

	public async Task<Result<DataSourceDto>> Handle(
		UpdateDataSourceCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<DataSourceDto>(Error.Forbidden);
		}

		var dataSource = await _dataSources.GetByIdAsync(request.Id, cancellationToken);
		if (dataSource is null || dataSource.IsDeleted)
		{
			return Result.Failure<DataSourceDto>(Error.NotFound(nameof(DataSource), request.Id));
		}

		var typeExists = await _dataSourceTypes.GetByIdAsync(request.DataSourceTypeId, cancellationToken);
		if (typeExists is null)
		{
			return Result.Failure<DataSourceDto>(Error.NotFound(nameof(DataSourceType), request.DataSourceTypeId));
		}

		if (!string.Equals(dataSource.Name, request.Name, StringComparison.OrdinalIgnoreCase))
		{
			var nameExists = await _dataSources.NameExistsAsync(request.Name, cancellationToken);
			if (nameExists)
			{
				return Result.Failure<DataSourceDto>(Error.AlreadyExists(nameof(DataSource), request.Name));
			}
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		dataSource.Name = request.Name.Trim();
		dataSource.Description = request.Description?.Trim();
		dataSource.DataSourceTypeId = request.DataSourceTypeId;
		dataSource.ConnectionStringEncrypted = request.ConnectionString;
		dataSource.Configuration = request.Configuration;
		dataSource.IsActive = request.IsActive;
		dataSource.ModifiedAt = now;
		dataSource.ModifiedBy = userEmail;

		await _dataSources.UpdateAsync(dataSource, cancellationToken);
		await _dataSources.SaveChangesAsync(cancellationToken);

		dataSource.DataSourceType = typeExists;

		return Result.Success(dataSource.ToDto());
	}
}
