using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;

/// <summary>
/// Zwraca WSZYSTKIE modele AI (włącznie z nieaktywnymi) na potrzeby listy CRUD w panelu administracyjnym.
/// </summary>
public sealed record GetAllAiModelsQuery : IRequest<Result<IReadOnlyList<AiModelDetailDto>>>;

/// <summary>
/// Obsługuje zapytanie <see cref="GetAllAiModelsQuery"/>.
/// Zwraca wszystkie modele AI (aktywne i nieaktywne). Wymaga roli Admin.
/// </summary>
public sealed class GetAllAiModelsQueryHandler
	: IRequestHandler<GetAllAiModelsQuery, Result<IReadOnlyList<AiModelDetailDto>>>
{
	private readonly IAiModelsRepository _aiModels;
	private readonly ICurrentUserService _currentUser;

	public GetAllAiModelsQueryHandler(IAiModelsRepository aiModels, ICurrentUserService currentUser)
	{
		_aiModels = aiModels;
		_currentUser = currentUser;
	}

	public async Task<Result<IReadOnlyList<AiModelDetailDto>>> Handle(
		GetAllAiModelsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<IReadOnlyList<AiModelDetailDto>>(Error.Forbidden);

		var models = await _aiModels.GetAllWithTypeAsync(cancellationToken);
		return Result.Success<IReadOnlyList<AiModelDetailDto>>(
			models.Select(x => x.ToDetailDto()).ToList());
	}
}
