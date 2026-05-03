using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Application.Admin.Users.DTOs;

/// <summary>
/// Klasa rozszerzająca mapująca encję <see cref="User"/> na <see cref="UserSummaryDto"/>.
/// </summary>
public static class UserSummaryMapper
{
	public static UserSummaryDto ToSummaryDto(this User user) => new()
	{
		Id = user.Id,
		Email = user.Email,
		FirstName = user.FirstName,
		LastName = user.LastName,
		IsActive = user.IsActive,
		IsBlocked = user.IsBlocked,
		CreatedAt = user.CreatedAt,
		Roles = user.UserRoles
			.Select(ur => ur.Role.Name)
			.ToList()
			.AsReadOnly()
	};
}
