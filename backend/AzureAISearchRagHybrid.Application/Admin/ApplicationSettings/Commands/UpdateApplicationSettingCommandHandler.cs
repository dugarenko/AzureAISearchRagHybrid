using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateApplicationSettingCommand"/>.
/// Waliduje wartość na podstawie <see cref="ApplicationSettingValueType"/> ustawienia,
/// ustawia pola ModifiedAt/ModifiedBy i zapisuje zmiany. Wymaga roli Admin.
/// </summary>
public sealed class UpdateApplicationSettingCommandHandler
	: IRequestHandler<UpdateApplicationSettingCommand, Result<ApplicationSettingDto>>
{
	private readonly IApplicationSettingRepository _settings;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public UpdateApplicationSettingCommandHandler(
		IApplicationSettingRepository settings,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_settings = settings;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result<ApplicationSettingDto>> Handle(
		UpdateApplicationSettingCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<ApplicationSettingDto>(Error.Forbidden);
		}

		var setting = await _settings.GetByIdAsync(request.Id, cancellationToken);
		if (setting is null)
		{
			return Result.Failure<ApplicationSettingDto>(
				Error.NotFound(nameof(ApplicationSetting), request.Id));
		}

		var trimmedValue = request.Value.Trim();

		var validationError = ValidateValue(setting.ValueType, trimmedValue);
		if (validationError is not null)
		{
			return Result.Failure<ApplicationSettingDto>(validationError);
		}

		setting.Value = trimmedValue;
		setting.ModifiedAt = DateTime.UtcNow;
		setting.ModifiedBy = _currentUser.Email ?? _currentUser.DisplayName ?? "admin";

		await _settings.UpdateAsync(setting, cancellationToken);
		await _settings.SaveChangesAsync(cancellationToken);

		return Result.Success(new ApplicationSettingDto
		{
			Id = setting.Id,
			Key = setting.Key,
			Value = setting.Value,
			ValueType = setting.ValueType.ToString(),
			Description = setting.Description,
			ModifiedAt = setting.ModifiedAt,
			ModifiedBy = setting.ModifiedBy
		});
	}

	/// <summary>
	/// Waliduje <paramref name="value"/> na podstawie <paramref name="valueType"/> ustawienia.
	/// Zwraca <see cref="Error"/> gdy wartość jest nieprawidłowa, lub <c>null</c> gdy jest poprawna.
	/// </summary>
	private Error? ValidateValue(string valueType, string value)
	{
		if (!Enum.TryParse<ApplicationSettingValueType>(valueType, ignoreCase: true, out var type))
		{
			return null;
		}

		return type switch
		{
			ApplicationSettingValueType.Boolean
				when !bool.TryParse(value, out _)
				=> new Error(
					nameof(ErrorMessages.ApplicationSetting_InvalidBooleanValue).Replace("_", "."),
					_localizer[nameof(ErrorMessages.ApplicationSetting_InvalidBooleanValue)],
					ErrorType.Validation),

			ApplicationSettingValueType.Integer
				when !int.TryParse(value, out var n) || n <= 0
				=> new Error(
					nameof(ErrorMessages.ApplicationSetting_InvalidIntegerValue).Replace("_", "."),
					_localizer[nameof(ErrorMessages.ApplicationSetting_InvalidIntegerValue)],
					ErrorType.Validation),

			_ => null
		};
	}
}
