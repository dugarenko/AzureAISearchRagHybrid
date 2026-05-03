using AzureAISearchRagHybrid.Application.Admin.Users.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Users.Queries;

/// <summary>
/// Zapytanie pobierające stronicowaną listę użytkowników systemu.
/// </summary>
public sealed record GetUsersQuery : IRequest<Result<PagedResult<UserSummaryDto>>>
{
	public int Page { get; init; } = 1;
	public int PageSize { get; init; } = 10;
	public bool IncludeInactive { get; init; } = false;
}
