using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetPromptTemplatesQuery"/>.
/// Zwraca listę szablonow promptów. Wymaga roli Admin.
/// </summary>
public sealed class GetPromptTemplatesQueryHandler
	: IRequestHandler<GetPromptTemplatesQuery, Result<IReadOnlyList<PromptTemplateDto>>>
{
	private readonly IPromptTemplateRepository _promptTemplates;
	private readonly ICurrentUserService _currentUser;

	public GetPromptTemplatesQueryHandler(
		IPromptTemplateRepository promptTemplates,
		ICurrentUserService currentUser)
	{
		_promptTemplates = promptTemplates;
		_currentUser = currentUser;
	}

	public async Task<Result<IReadOnlyList<PromptTemplateDto>>> Handle(
		GetPromptTemplatesQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<IReadOnlyList<PromptTemplateDto>>(Error.Forbidden);

		IReadOnlyList<Core.Entities.PromptTemplate> templates;

		if (request.OnlyActive)
		{
			templates = await _promptTemplates.GetActiveAsync(cancellationToken);
		}
		else
		{
			var paged = await _promptTemplates.GetAllAsync(
				page: 1,
				pageSize: int.MaxValue,
				includeInactive: true,
				cancellationToken: cancellationToken);

			templates = paged.Items;
		}

		var dtos = templates
			.Select(x => x.ToDto())
			.ToList() as IReadOnlyList<PromptTemplateDto>;

		return Result.Success(dtos);
	}
}
