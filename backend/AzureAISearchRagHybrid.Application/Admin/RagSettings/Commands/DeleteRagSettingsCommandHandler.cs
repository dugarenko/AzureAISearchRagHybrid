using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="DeleteRagSettingsCommand"/>.
/// Usuwa konfigurację RAG. Nie można usunąć konfiguracji domyślnej. Wymaga roli Admin.
/// </summary>
public sealed class DeleteRagSettingsCommandHandler : IRequestHandler<DeleteRagSettingsCommand, Result>
{
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public DeleteRagSettingsCommandHandler(
		IRagSettingsRepository ragSettings,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_ragSettings = ragSettings;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(DeleteRagSettingsCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var settings = await _ragSettings.GetByIdAsync(request.Id, cancellationToken);
		if (settings is null)
		{
			return Result.Failure(Error.NotFound(nameof(RagSetting), request.Id));
		}

		if (settings.IsDefault)
		{
			return Result.Failure(Error.ValidationFailed(
				_localizer[nameof(ErrorMessages.RagSettings_IsDefault)]));
		}

		await _ragSettings.DeleteAsync(request.Id, cancellationToken);
		await _ragSettings.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}

