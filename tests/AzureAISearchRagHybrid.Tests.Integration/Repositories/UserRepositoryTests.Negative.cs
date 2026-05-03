using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class UserRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByEmailAsync_NonExistingEmail_ReturnsNull()
	{
		var result = await _repo.GetByEmailAsync("no-such@test.local");

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetAllAsync_ExcludesAdmins()
	{
		var adminRole = await SeedRoleAsync(RoleNames.Admin);
		var adminUser = NewUser("admin-excl@test.local");
		Db.Users.Add(adminUser);
		await Db.SaveChangesAsync();
		Db.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id, CreatedAt = DateTime.UtcNow, CreatedBy = "test" });
		await Db.SaveChangesAsync();

		var normalUser = NewUser("normal-incl@test.local");
		Db.Users.Add(normalUser);
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50);

		result.Items.Should().NotContain(x => x.Email == "admin-excl@test.local");
		result.Items.Should().Contain(x => x.Email == "normal-incl@test.local");
	}

	[Fact]
	public async Task EmailExistsAsync_NonExistingEmail_ReturnsFalse()
	{
		var result = await _repo.EmailExistsAsync("no-such-email@test.local");

		result.Should().BeFalse();
	}

	[Fact]
	public async Task SetBlockedAsync_UnblocksUser()
	{
		var user = NewUser("unblock-me@test.local");
		user.IsBlocked = true;
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		await _repo.SetBlockedAsync(user.Id, isBlocked: false, "admin@test.com", DateTime.UtcNow);
		await _repo.SaveChangesAsync();

		var stored = await Db.Users.FindAsync(user.Id);
		stored!.IsBlocked.Should().BeFalse();
		stored.ModifiedBy.Should().Be("admin@test.com");
		stored.ModifiedAt.Should().NotBeNull();
	}

	[Fact]
	public async Task DeleteAsync_SetsIsDeletedAndIsActiveFalse()
	{
		var user = NewUser("del-user@test.local");
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(user.Id);
		await _repo.SaveChangesAsync();

		var stored = await Db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == user.Id);
		stored!.IsDeleted.Should().BeTrue();
		stored.IsActive.Should().BeFalse();
	}

	[Fact]
	public async Task GetRoleNamesAsync_NonExistingUser_ReturnsEmpty()
	{
		var result = await _repo.GetRoleNamesAsync(int.MaxValue);

		result.Should().BeEmpty();
	}
}
