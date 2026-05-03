using AzureAISearchRagHybrid.Application.Admin.DataSources.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreateDataSourceCommand"/>.
/// Weryfikuje unikalność nazwy i tworzy nowe źródło danych. Wymaga roli Admin.
/// </summary>
public sealed class CreateDataSourceCommandHandler
	: IRequestHandler<CreateDataSourceCommand, Result<DataSourceDto>>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly IDataSourceTypeRepository _dataSourceTypes;
	private readonly ICurrentUserService _currentUser;

	public CreateDataSourceCommandHandler(
		IDataSourceRepository dataSources,
		IDataSourceTypeRepository dataSourceTypes,
		ICurrentUserService currentUser)
	{
		_dataSources = dataSources;
		_dataSourceTypes = dataSourceTypes;
		_currentUser = currentUser;
	}

	public async Task<Result<DataSourceDto>> Handle(
		CreateDataSourceCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<DataSourceDto>(Error.Forbidden);
		}

		var typeExists = await _dataSourceTypes.GetByIdAsync(request.DataSourceTypeId, cancellationToken);
		if (typeExists is null)
		{
			return Result.Failure<DataSourceDto>(Error.NotFound(nameof(DataSourceType), request.DataSourceTypeId));
		}

		var nameExists = await _dataSources.NameExistsAsync(request.Name, cancellationToken);
		if (nameExists)
		{
			return Result.Failure<DataSourceDto>(Error.AlreadyExists(nameof(DataSource), request.Name));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var dataSource = new DataSource
		{
			Name = request.Name.Trim(),
			Description = request.Description?.Trim(),
			DataSourceTypeId = request.DataSourceTypeId,
			ConnectionStringEncrypted = request.ConnectionString,
			Configuration = request.Configuration,
			IsActive = true,
			IsDeleted = false,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		var created = await _dataSources.AddAsync(dataSource, cancellationToken);
		await _dataSources.SaveChangesAsync(cancellationToken);

		// Reload with navigation property
		created.DataSourceType = typeExists;

		return Result.Success(created.ToDto());
	}
}
