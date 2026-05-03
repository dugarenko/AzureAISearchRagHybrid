using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ConversationRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsConversation()
	{
		var user = await SeedUserAsync($"conv-get@test.local");
		var conv = NewConversation(user.Id, "GetById");
		Db.Conversations.Add(conv);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(conv.Id);

		result.Should().NotBeNull();
		result!.Title.Should().Be("GetById");
	}

	[Fact]
	public async Task GetWithMessagesAsync_LoadsMessages()
	{
		var user = await SeedUserAsync($"conv-msgs@test.local");
		var conv = NewConversation(user.Id, "WithMessages");
		Db.Conversations.Add(conv);
		await Db.SaveChangesAsync();

		Db.ConversationMessages.Add(new ConversationMessage
		{
			ConversationId = conv.Id,
			Role = 1,
			Content = "Hello",
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		});
		await Db.SaveChangesAsync();

		var result = await _repo.GetWithMessagesAsync(conv.Id);

		result.Should().NotBeNull();
		result!.ConversationMessages.Should().HaveCount(1);
	}

	[Fact]
	public async Task GetByUserIdAsync_PaginatesCorrectly()
	{
		var user = await SeedUserAsync($"conv-page@test.local");
		for (var i = 1; i <= 5; i++)
			Db.Conversations.Add(NewConversation(user.Id, $"page-conv-{i}"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByUserIdAsync(user.Id, page: 1, pageSize: 3);

		result.Items.Should().HaveCount(3);
		result.TotalCount.Should().BeGreaterThanOrEqualTo(5);
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsConversation()
	{
		var user = await SeedUserAsync($"conv-add@test.local");
		var conv = NewConversation(user.Id, "persisted");

		await _repo.AddAsync(conv);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(conv.Id);
		stored.Should().NotBeNull();
		stored!.Title.Should().Be("persisted");
	}

	[Fact]
	public async Task DeleteAsync_MarksConversationAsDeleted()
	{
		var user = await SeedUserAsync($"conv-del@test.local");
		var conv = NewConversation(user.Id, "to-delete");
		Db.Conversations.Add(conv);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(conv.Id);
		await _repo.SaveChangesAsync();

		var stored = await Db.Conversations.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == conv.Id);
		stored!.IsDeleted.Should().BeTrue();
	}

	[Fact]
	public async Task ExistsAsync_ExistingId_ReturnsTrue()
	{
		var user = await SeedUserAsync($"conv-exists@test.local");
		var conv = NewConversation(user.Id);
		Db.Conversations.Add(conv);
		await Db.SaveChangesAsync();

		var result = await _repo.ExistsAsync(conv.Id);

		result.Should().BeTrue();
	}
}
