using AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetAiModelsQuery"/>.
/// Zwraca aktywne modele AI pogrupowane według typu. Wymaga roli Admin.
/// </summary>
public sealed class GetAiModelsQueryHandler : IRequestHandler<GetAiModelsQuery, Result<AiModelsDto>>
{
	private readonly IAiModelsRepository _aiModels;
	private readonly ICurrentUserService _currentUser;

	public GetAiModelsQueryHandler(IAiModelsRepository aiModels, ICurrentUserService currentUser)
	{
		_aiModels = aiModels;
		_currentUser = currentUser;
	}

	public async Task<Result<AiModelsDto>> Handle(GetAiModelsQuery request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<AiModelsDto>(Error.Forbidden);

		var models = await _aiModels.GetAllActiveWithTypeAsync(cancellationToken);

		var dto = new AiModelsDto
		{
			Types = models
				.GroupBy(m => m.Type)
				.OrderBy(g => g.Key.Id)
				.Select(g => new AiModelTypeDto
				{
					Id = g.Key.Id,
					TypeName = g.Key.Name,
					Models = g.Select(m => m.ToItemDto()).ToList()
				})
				.ToList()
		};

		return Result.Success(dto);
	}
}
