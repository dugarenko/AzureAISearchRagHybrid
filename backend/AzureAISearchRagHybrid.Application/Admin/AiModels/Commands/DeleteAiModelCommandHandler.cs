using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Polecenie usunięcia modelu AI.
/// </summary>
public sealed record DeleteAiModelCommand(int Id) : IRequest<Result>;

/// <summary>
/// Obsługuje polecenie <see cref="DeleteAiModelCommand"/>.
/// Usuwa model AI z bazy danych. Wymaga roli Admin.
/// </summary>
public sealed class DeleteAiModelCommandHandler : IRequestHandler<DeleteAiModelCommand, Result>
{
	private readonly IAiModelsRepository _aiModels;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public DeleteAiModelCommandHandler(
		IAiModelsRepository aiModels,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_aiModels = aiModels;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(DeleteAiModelCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var exists = await _aiModels.ExistsAsync(request.Id, cancellationToken);
		if (!exists)
		{
			return Result.Failure(Error.NotFound(nameof(AiModel), request.Id));
		}

		var isUsed = await _aiModels.IsUsedByRagSettingsAsync(request.Id, cancellationToken);
		if (isUsed)
		{
			return Result.Failure(Error.ValidationFailed(
				_localizer[nameof(ErrorMessages.AiModel_UsedByRagSettings)]));
		}

		await _aiModels.DeleteAsync(request.Id, cancellationToken);
		await _aiModels.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
