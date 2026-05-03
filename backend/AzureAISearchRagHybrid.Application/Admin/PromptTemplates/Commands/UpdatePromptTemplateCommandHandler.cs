using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdatePromptTemplateCommand"/>.
/// Aktualizuje szablon promptu. Weryfikuje unikalność nazwy przy zmianie. Wymaga roli Admin.
/// </summary>
public sealed class UpdatePromptTemplateCommandHandler
	: IRequestHandler<UpdatePromptTemplateCommand, Result<PromptTemplateDto>>
{
	private readonly IPromptTemplateRepository _promptTemplates;
	private readonly ICurrentUserService _currentUser;

	public UpdatePromptTemplateCommandHandler(
		IPromptTemplateRepository promptTemplates,
		ICurrentUserService currentUser)
	{
		_promptTemplates = promptTemplates;
		_currentUser = currentUser;
	}

	public async Task<Result<PromptTemplateDto>> Handle(
		UpdatePromptTemplateCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<PromptTemplateDto>(Error.Forbidden);
		}

		var template = await _promptTemplates.GetByIdAsync(request.Id, cancellationToken);

		if (template is null)
		{
			return Result.Failure<PromptTemplateDto>(Error.NotFound(nameof(PromptTemplate), request.Id));
		}

		// Sprawdzenie unikalności nazwy przy zmianie
		if (!string.Equals(template.Name, request.Name, StringComparison.OrdinalIgnoreCase))
		{
			var nameExists = await _promptTemplates.NameExistsAsync(request.Name, cancellationToken);
			if (nameExists)
			{
				return Result.Failure<PromptTemplateDto>(Error.AlreadyExists(nameof(PromptTemplate), request.Name));
			}
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		template.Name = request.Name.Trim();
		template.Description = request.Description?.Trim();
		template.SystemPrompt = request.SystemPrompt;
		template.ContextTemplate = request.ContextTemplate;
		template.IsDefault = request.IsDefault;
		template.IsActive = request.IsActive;
		template.ModifiedAt = now;
		template.ModifiedBy = userEmail;

		await _promptTemplates.UpdateAsync(template, cancellationToken);

		// If this template should be default, clear the flag from all others
		if (request.IsDefault)
			await _promptTemplates.SetDefaultAsync(template.Id, cancellationToken);

		await _promptTemplates.SaveChangesAsync(cancellationToken);

		return Result.Success(template.ToDto());
	}
}
