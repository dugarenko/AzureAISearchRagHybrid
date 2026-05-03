using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreateAiModelCommand"/>.
/// Tworzy nowy model AI w bazie danych. Wymaga roli Admin.
/// </summary>
public sealed class CreateAiModelCommandHandler
	: IRequestHandler<CreateAiModelCommand, Result<AiModelDetailDto>>
{
	private readonly IAiModelsRepository _aiModels;
	private readonly ICurrentUserService _currentUser;

	public CreateAiModelCommandHandler(IAiModelsRepository aiModels, ICurrentUserService currentUser)
	{
		_aiModels = aiModels;
		_currentUser = currentUser;
	}

	public async Task<Result<AiModelDetailDto>> Handle(
		CreateAiModelCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<AiModelDetailDto>(Error.Forbidden);
		}

		var nameExists = await _aiModels.NameExistsInTypeAsync(
			request.Name, request.TypeId, cancellationToken);
		if (nameExists)
		{
			return Result.Failure<AiModelDetailDto>(
				Error.AlreadyExists(nameof(AiModel), request.Name));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var entity = new AiModel
		{
			Name = request.Name.Trim(),
			TypeId = request.TypeId,
			IsActive = request.IsActive,
			SortOrder = request.SortOrder,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		var created = await _aiModels.AddAsync(entity, cancellationToken);
		await _aiModels.SaveChangesAsync(cancellationToken);

		var withType = await _aiModels.GetByIdWithTypeAsync(created.Id, cancellationToken);
		return Result.Success(withType!.ToDetailDto());
	}
}
