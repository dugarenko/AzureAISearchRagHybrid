using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetRagSettingByIdQuery"/>.
/// Zwraca konfigurację RAG o podanym ID. Wymaga roli Admin.
/// </summary>
public sealed class GetRagSettingByIdQueryHandler
	: IRequestHandler<GetRagSettingByIdQuery, Result<RagSettingsDto>>
{
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ICurrentUserService _currentUser;

	public GetRagSettingByIdQueryHandler(
		IRagSettingsRepository ragSettings,
		ICurrentUserService currentUser)
	{
		_ragSettings = ragSettings;
		_currentUser = currentUser;
	}

	public async Task<Result<RagSettingsDto>> Handle(
		GetRagSettingByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<RagSettingsDto>(Error.Forbidden);

		var setting = await _ragSettings.GetByIdAsync(request.Id, cancellationToken);

		if (setting is null)
			return Result.Failure<RagSettingsDto>(Error.NotFound(nameof(RagSetting), request.Id));

		return Result.Success(setting.ToDto());
	}
}
