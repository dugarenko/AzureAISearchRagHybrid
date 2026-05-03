using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class ConversationRepositoryTests : RepositoryTestBase
{
	private readonly ConversationRepository _repo;

	public ConversationRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new ConversationRepository(Db, Localizer);
	}

	private async Task<User> SeedUserAsync(string email)
	{
		var existing = await Db.Users.FirstOrDefaultAsync(u => u.Email == email);
		if (existing != null)
		{
			return existing;
		}

		var user = new User
		{
			Email = email,
			PasswordHash = "hash",
			FirstName = "Test",
			LastName = "User",
			IsActive = true,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
		Db.Users.Add(user);
		await Db.SaveChangesAsync();
		return user;
	}

	private static Conversation NewConversation(int userId, string title = "Test", bool isDeleted = false)
	{
		return new Conversation
		{
			UserId = userId,
			Title = title,
			IsDeleted = isDeleted,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
