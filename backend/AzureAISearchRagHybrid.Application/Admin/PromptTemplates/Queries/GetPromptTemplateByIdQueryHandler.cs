using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetPromptTemplateByIdQuery"/>.
/// Zwraca szablon promptu o podanym ID. Wymaga roli Admin.
/// </summary>
public sealed class GetPromptTemplateByIdQueryHandler
	: IRequestHandler<GetPromptTemplateByIdQuery, Result<PromptTemplateDto>>
{
	private readonly IPromptTemplateRepository _promptTemplates;
	private readonly ICurrentUserService _currentUser;

	public GetPromptTemplateByIdQueryHandler(
		IPromptTemplateRepository promptTemplates,
		ICurrentUserService currentUser)
	{
		_promptTemplates = promptTemplates;
		_currentUser = currentUser;
	}

	public async Task<Result<PromptTemplateDto>> Handle(
		GetPromptTemplateByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<PromptTemplateDto>(Error.Forbidden);

		var template = await _promptTemplates.GetByIdAsync(request.TemplateId, cancellationToken);

		if (template is null)
			return Result.Failure<PromptTemplateDto>(Error.NotFound(nameof(PromptTemplate), request.TemplateId));

		return Result.Success(template.ToDto());
	}
}
