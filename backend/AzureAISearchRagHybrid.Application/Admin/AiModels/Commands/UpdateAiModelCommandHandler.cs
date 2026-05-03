using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateAiModelCommand"/>.
/// Aktualizuje dane modelu AI. Wymaga roli Admin.
/// </summary>
public sealed class UpdateAiModelCommandHandler
	: IRequestHandler<UpdateAiModelCommand, Result<AiModelDetailDto>>
{
	private readonly IAiModelsRepository _aiModels;
	private readonly ICurrentUserService _currentUser;

	public UpdateAiModelCommandHandler(IAiModelsRepository aiModels, ICurrentUserService currentUser)
	{
		_aiModels = aiModels;
		_currentUser = currentUser;
	}

	public async Task<Result<AiModelDetailDto>> Handle(
		UpdateAiModelCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<AiModelDetailDto>(Error.Forbidden);
		}

		var entity = await _aiModels.GetByIdWithTypeAsync(request.Id, cancellationToken);
		if (entity is null)
		{
			return Result.Failure<AiModelDetailDto>(Error.NotFound(nameof(AiModel), request.Id));
		}

		var nameChanged = !string.Equals(entity.Name, request.Name, StringComparison.OrdinalIgnoreCase)
						  || entity.TypeId != request.TypeId;
		if (nameChanged)
		{
			var nameExists = await _aiModels.NameExistsInTypeAsync(
				request.Name, request.TypeId, request.Id, cancellationToken);
			if (nameExists)
			{
				return Result.Failure<AiModelDetailDto>(
					Error.AlreadyExists(nameof(AiModel), request.Name));
			}
		}

		entity.Name = request.Name.Trim();
		entity.TypeId = request.TypeId;
		entity.SortOrder = request.SortOrder;
		entity.IsActive = request.IsActive;
		entity.ModifiedAt = DateTime.UtcNow;
		entity.ModifiedBy = _currentUser.Email ?? "system";

		await _aiModels.UpdateAsync(entity, cancellationToken);
		await _aiModels.SaveChangesAsync(cancellationToken);

		var updated = await _aiModels.GetByIdWithTypeAsync(entity.Id, cancellationToken);
		return Result.Success(updated!.ToDetailDto());
	}
}
