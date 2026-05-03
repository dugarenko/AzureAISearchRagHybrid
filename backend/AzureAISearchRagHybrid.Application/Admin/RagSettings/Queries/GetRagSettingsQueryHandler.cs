using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetRagSettingsQuery"/>.
/// Zwraca listę aktywnych konfiguracji RAG. Wymaga roli Admin.
/// </summary>
public sealed class GetRagSettingsQueryHandler
	: IRequestHandler<GetRagSettingsQuery, Result<IReadOnlyList<RagSettingsDto>>>
{
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ICurrentUserService _currentUser;

	public GetRagSettingsQueryHandler(
		IRagSettingsRepository ragSettings,
		ICurrentUserService currentUser)
	{
		_ragSettings = ragSettings;
		_currentUser = currentUser;
	}

	public async Task<Result<IReadOnlyList<RagSettingsDto>>> Handle(
		GetRagSettingsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<IReadOnlyList<RagSettingsDto>>(Error.Forbidden);

		var settings = await _ragSettings.GetAllActiveAsync(cancellationToken);

		var dtos = settings
			.Select(x => x.ToDto())
			.ToList() as IReadOnlyList<RagSettingsDto>;

		return Result.Success(dtos);
	}
}
