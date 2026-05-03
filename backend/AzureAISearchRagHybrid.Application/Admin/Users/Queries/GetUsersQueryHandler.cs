using AzureAISearchRagHybrid.Application.Admin.Users.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Users.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetUsersQuery"/>.
/// Zwraca stronicowaną listę użytkowników. Wymaga roli Admin.
/// </summary>
public sealed class GetUsersQueryHandler
	: IRequestHandler<GetUsersQuery, Result<PagedResult<UserSummaryDto>>>
{
	private readonly IUserRepository _users;
	private readonly ICurrentUserService _currentUser;

	public GetUsersQueryHandler(IUserRepository users, ICurrentUserService currentUser)
	{
		_users = users;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<UserSummaryDto>>> Handle(
		GetUsersQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<PagedResult<UserSummaryDto>>(Error.Forbidden);

		var paged = await _users.GetAllAsync(
			request.Page,
			request.PageSize,
			request.IncludeInactive,
			cancellationToken);

		return Result.Success(paged.Map(u => u.ToSummaryDto()));
	}
}
