using AzureAISearchRagHybrid.Application.Admin.RagSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreateRagSettingsCommand"/>.
/// Weryfikuje unikalność nazwy i tworzy nową konfigurację RAG. Wymaga roli Admin.
/// </summary>
public sealed class CreateRagSettingsCommandHandler
	: IRequestHandler<CreateRagSettingsCommand, Result<RagSettingsDto>>
{
	private readonly IRagSettingsRepository _ragSettings;
	private readonly ICurrentUserService _currentUser;

	public CreateRagSettingsCommandHandler(
		IRagSettingsRepository ragSettings,
		ICurrentUserService currentUser)
	{
		_ragSettings = ragSettings;
		_currentUser = currentUser;
	}

	public async Task<Result<RagSettingsDto>> Handle(
		CreateRagSettingsCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<RagSettingsDto>(Error.Forbidden);
		}

		var nameExists = await _ragSettings.NameExistsAsync(request.Name, cancellationToken);
		if (nameExists)
		{
			return Result.Failure<RagSettingsDto>(
				Error.AlreadyExists(nameof(RagSetting), request.Name));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var entity = new RagSetting
		{
			Name = request.Name.Trim(),
			ChunkSize = request.ChunkSize,
			ChunkOverlap = request.ChunkOverlap,
			TopK = request.TopK,
			Temperature = request.Temperature,
			MaxTokens = request.MaxTokens,
			EmbeddingModelId = request.EmbeddingModelId,
			ChatModelId = request.ChatModelId,
			SearchIndexId = request.SearchIndexId,
			IsDefault = request.IsDefault,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		var created = await _ragSettings.AddAsync(entity, cancellationToken);

		if (request.IsDefault)
		{
			await _ragSettings.SetDefaultAsync(created.Id, cancellationToken);
		}

		await _ragSettings.SaveChangesAsync(cancellationToken);

		var withIncludes = await _ragSettings.GetByIdAsync(created.Id, cancellationToken);
		return Result.Success(withIncludes!.ToDto());
	}
}
