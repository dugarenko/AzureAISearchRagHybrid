using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Queries;

/// <summary>
/// Zapytanie pobierające wszystkie ustawienia aplikacji.
/// </summary>
public sealed record GetApplicationSettingsQuery : IRequest<Result<IReadOnlyList<ApplicationSettingDto>>>;

/// <summary>
/// Obsługuje zapytanie <see cref="GetApplicationSettingsQuery"/>.
/// Zwraca wszystkie ustawienia aplikacji. Wymaga roli Admin.
/// </summary>
public sealed class GetApplicationSettingsQueryHandler
	: IRequestHandler<GetApplicationSettingsQuery, Result<IReadOnlyList<ApplicationSettingDto>>>
{
	private readonly IApplicationSettingRepository _settings;
	private readonly ICurrentUserService _currentUser;

	public GetApplicationSettingsQueryHandler(
		IApplicationSettingRepository settings,
		ICurrentUserService currentUser)
	{
		_settings = settings;
		_currentUser = currentUser;
	}

	public async Task<Result<IReadOnlyList<ApplicationSettingDto>>> Handle(
		GetApplicationSettingsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<IReadOnlyList<ApplicationSettingDto>>(Error.Forbidden);

		var settings = await _settings.GetAllAsync(cancellationToken);

		var dtos = (IReadOnlyList<ApplicationSettingDto>)settings
			.Select(s => new ApplicationSettingDto
			{
				Id = s.Id,
				Key = s.Key,
				Value = s.Value,
				ValueType = s.ValueType ?? "String",
				Description = s.Description,
				ModifiedAt = s.ModifiedAt,
				ModifiedBy = s.ModifiedBy
			})
			.ToList();

		return Result.Success(dtos);
	}
}
