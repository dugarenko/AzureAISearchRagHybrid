using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateRagSettingsCommand"/>.
/// Aktualizuje konfigurację RAG. Weryfikuje unikalność nazwy przy zmianie. Wymaga roli Admin.
/// </summary>
public sealed class UpdateRagSettingsCommandHandler
	: IRequestHandler<UpdateRagSettingsCommand, Result<RagSettingsDto>>
{
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ICurrentUserService _currentUser;

	public UpdateRagSettingsCommandHandler(
		IRagSettingsRepository ragSettings,
		ICurrentUserService currentUser)
	{
		_ragSettings = ragSettings;
		_currentUser = currentUser;
	}

	public async Task<Result<RagSettingsDto>> Handle(
		UpdateRagSettingsCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<RagSettingsDto>(Error.Forbidden);
		}

		var settings = await _ragSettings.GetByIdAsync(request.Id, cancellationToken);

		if (settings is null)
		{
			return Result.Failure<RagSettingsDto>(Error.NotFound(nameof(Core.Entities.RagSetting), request.Id));
		}

		if (!string.Equals(settings.Name, request.Name, StringComparison.OrdinalIgnoreCase))
		{
			var nameExists = await _ragSettings.NameExistsAsync(request.Name, cancellationToken);
			if (nameExists)
			{
				return Result.Failure<RagSettingsDto>(Error.AlreadyExists(nameof(Core.Entities.RagSetting), request.Name));
			}
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		settings.Name = request.Name.Trim();
		settings.ChunkSize = request.ChunkSize;
		settings.ChunkOverlap = request.ChunkOverlap;
		settings.TopK = request.TopK;
		settings.Temperature = request.Temperature;
		settings.MaxTokens = request.MaxTokens;
		settings.EmbeddingModelId = request.EmbeddingModelId;
		settings.ChatModelId = request.ChatModelId;
		settings.SearchIndexId = request.SearchIndexId;
		settings.IsDefault = request.IsDefault;
		settings.ModifiedAt = now;
		settings.ModifiedBy = userEmail;

		await _ragSettings.UpdateAsync(settings, cancellationToken);

		if (request.IsDefault)
			await _ragSettings.SetDefaultAsync(settings.Id, cancellationToken);

		await _ragSettings.SaveChangesAsync(cancellationToken);

		return Result.Success(settings.ToDto());
	}
}
