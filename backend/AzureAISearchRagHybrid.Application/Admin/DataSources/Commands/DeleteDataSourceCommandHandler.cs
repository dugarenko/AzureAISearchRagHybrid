using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="DeleteDataSourceCommand"/>.
/// Usuwa źródło danych z bazy. Wymaga roli Admin.
/// </summary>
public sealed class DeleteDataSourceCommandHandler : IRequestHandler<DeleteDataSourceCommand, Result>
{
	private readonly IDataSourceRepository _dataSources;
	private readonly ICurrentUserService _currentUser;

	public DeleteDataSourceCommandHandler(
		IDataSourceRepository dataSources,
		ICurrentUserService currentUser)
	{
		_dataSources = dataSources;
		_currentUser = currentUser;
	}

	public async Task<Result> Handle(DeleteDataSourceCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var exists = await _dataSources.ExistsAsync(request.Id, cancellationToken);

		if (!exists)
		{
			return Result.Failure(Error.NotFound(nameof(DataSource), request.Id));
		}

		await _dataSources.DeleteAsync(request.Id, cancellationToken);
		await _dataSources.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}

