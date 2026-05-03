using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreatePromptTemplateCommand"/>.
/// Weryfikuje unikalność nazwy i tworzy nowy szablon promptu. Wymaga roli Admin.
/// </summary>
public sealed class CreatePromptTemplateCommandHandler
	: IRequestHandler<CreatePromptTemplateCommand, Result<PromptTemplateDto>>
{
	private readonly IPromptTemplateRepository _promptTemplates;
	private readonly ICurrentUserService _currentUser;

	public CreatePromptTemplateCommandHandler(
		IPromptTemplateRepository promptTemplates,
		ICurrentUserService currentUser)
	{
		_promptTemplates = promptTemplates;
		_currentUser = currentUser;
	}

	public async Task<Result<PromptTemplateDto>> Handle(
		CreatePromptTemplateCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<PromptTemplateDto>(Error.Forbidden);
		}

		var nameExists = await _promptTemplates.NameExistsAsync(request.Name, cancellationToken);
		if (nameExists)
		{
			return Result.Failure<PromptTemplateDto>(Error.AlreadyExists(nameof(PromptTemplate), request.Name));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var template = new PromptTemplate
		{
			Name = request.Name.Trim(),
			Description = request.Description?.Trim(),
			SystemPrompt = request.SystemPrompt,
			ContextTemplate = request.ContextTemplate,
			IsDefault = request.IsDefault,
			IsActive = true,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		var created = await _promptTemplates.AddAsync(template, cancellationToken);

		// If this template should be default, clear the flag from all others
		if (request.IsDefault)
			await _promptTemplates.SetDefaultAsync(created.Id, cancellationToken);

		await _promptTemplates.SaveChangesAsync(cancellationToken);

		return Result.Success(created.ToDto());
	}
}
