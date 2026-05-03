using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class UserRepositoryTests : RepositoryTestBase
{
	private readonly UserRepository _repo;

	public UserRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new UserRepository(Db, Localizer);
	}

	private static User NewUser(string email, bool isActive = true)
	{
		return new User
		{
			Email = email,
			PasswordHash = "hash",
			FirstName = "Test",
			LastName = "User",
			IsActive = isActive,
			IsDeleted = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}

	private async Task<Role> SeedRoleAsync(string name)
	{
		var existing = await Db.Roles.FirstOrDefaultAsync(r => r.Name == name);
		if (existing != null)
		{
			return existing;
		}
		var role = new Role { Name = name, CreatedAt = DateTime.UtcNow, CreatedBy = "test" };
		Db.Roles.Add(role);
		await Db.SaveChangesAsync();
		return role;
	}
}
