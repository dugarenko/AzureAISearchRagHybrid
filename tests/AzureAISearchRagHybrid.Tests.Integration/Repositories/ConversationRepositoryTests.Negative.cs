using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ConversationRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByUserIdAsync_ReturnsOnlyNonDeletedConversationsForUser()
	{
		var user = await SeedUserAsync($"conv-byuser@test.local");
		Db.Conversations.AddRange(
			NewConversation(user.Id, "active-1"),
			NewConversation(user.Id, "active-2"),
			NewConversation(user.Id, "deleted", isDeleted: true));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByUserIdAsync(user.Id, page: 1, pageSize: 10);

		result.Items.Should().Contain(x => x.Title == "active-1");
		result.Items.Should().Contain(x => x.Title == "active-2");
		result.Items.Should().NotContain(x => x.Title == "deleted");
	}

	[Fact]
	public async Task GetAllAsync_ExcludesDeletedConversations()
	{
		var user = await SeedUserAsync($"conv-all@test.local");
		Db.Conversations.AddRange(
			NewConversation(user.Id, "all-active"),
			NewConversation(user.Id, "all-deleted", isDeleted: true));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync();

		result.Should().Contain(x => x.Title == "all-active");
		result.Should().NotContain(x => x.Title == "all-deleted");
	}

	[Fact]
	public async Task CountByUserIdAsync_CountsOnlyNonDeletedConversations()
	{
		var user = await SeedUserAsync($"conv-count@test.local");
		Db.Conversations.AddRange(
			NewConversation(user.Id),
			NewConversation(user.Id),
			NewConversation(user.Id, isDeleted: true));
		await Db.SaveChangesAsync();

		var count = await _repo.CountByUserIdAsync(user.Id);

		count.Should().Be(2);
	}

	[Fact]
	public async Task ExistsAsync_NonExistingId_ReturnsFalse()
	{
		var result = await _repo.ExistsAsync(int.MaxValue);

		result.Should().BeFalse();
	}
}
