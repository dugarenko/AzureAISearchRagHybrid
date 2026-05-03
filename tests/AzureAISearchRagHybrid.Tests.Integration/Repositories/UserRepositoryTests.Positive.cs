using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class UserRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsUser()
	{
		var user = NewUser("user-getbyid@test.local");
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(user.Id);

		result.Should().NotBeNull();
		result!.Email.Should().Be("user-getbyid@test.local");
	}

	[Fact]
	public async Task GetByEmailAsync_ExistingEmail_ReturnsUser()
	{
		Db.Users.Add(NewUser("user-byemail@test.local"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByEmailAsync("user-byemail@test.local");

		result.Should().NotBeNull();
	}

	[Fact]
	public async Task GetWithRolesAsync_LoadsUserRoles()
	{
		var user = NewUser("user-roles@test.local");
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		var role = await SeedRoleAsync($"TestRole-{Guid.NewGuid():N}");
		Db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id, CreatedAt = DateTime.UtcNow, CreatedBy = "test" });
		await Db.SaveChangesAsync();

		var result = await _repo.GetWithRolesAsync(user.Id);

		result.Should().NotBeNull();
		result!.UserRoles.Should().HaveCount(1);
		result.UserRoles.First().Role.Name.Should().Be(role.Name);
	}

	[Fact]
	public async Task GetAllAsync_IncludeInactive_ReturnsActiveAndInactiveUsers()
	{
		Db.Users.AddRange(
			NewUser("active-user@test.local", isActive: true),
			NewUser("inactive-user@test.local", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50, includeInactive: true);

		result.Items.Should().Contain(x => x.Email == "active-user@test.local");
		result.Items.Should().Contain(x => x.Email == "inactive-user@test.local");
	}

	[Fact]
	public async Task EmailExistsAsync_ExistingEmail_ReturnsTrue()
	{
		Db.Users.Add(NewUser("email-exists@test.local"));
		await Db.SaveChangesAsync();

		var result = await _repo.EmailExistsAsync("email-exists@test.local");

		result.Should().BeTrue();
	}

	[Fact]
	public async Task GetByActivationTokenAsync_ExistingToken_ReturnsUser()
	{
		var user = NewUser("token-user@test.local");
		user.ActivationToken = "unique-token-abc";
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByActivationTokenAsync("unique-token-abc");

		result.Should().NotBeNull();
		result!.Email.Should().Be("token-user@test.local");
	}

	[Fact]
	public async Task SetBlockedAsync_BlocksUser()
	{
		var user = NewUser("block-me@test.local");
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		await _repo.SetBlockedAsync(user.Id, isBlocked: true, "admin@test.com", DateTime.UtcNow);
		await _repo.SaveChangesAsync();

		var stored = await Db.Users.FindAsync(user.Id);
		stored!.IsBlocked.Should().BeTrue();
		stored.ModifiedBy.Should().Be("admin@test.com");
		stored.ModifiedAt.Should().NotBeNull();
	}

	[Fact]
	public async Task AddAsync_SaveChanges_PersistsUser()
	{
		var user = NewUser("add-user@test.local");

		await _repo.AddAsync(user);
		await _repo.SaveChangesAsync();

		var stored = await _repo.GetByIdAsync(user.Id);
		stored.Should().NotBeNull();
		stored!.Email.Should().Be("add-user@test.local");
	}

	[Fact]
	public async Task GetRoleNamesAsync_ReturnsRoleNamesForUser()
	{
		var user = NewUser("rolenames-user@test.local");
		Db.Users.Add(user);
		await Db.SaveChangesAsync();

		var role = await SeedRoleAsync($"SomeRole-{Guid.NewGuid():N}");
		Db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id, CreatedAt = DateTime.UtcNow, CreatedBy = "test" });
		await Db.SaveChangesAsync();

		var result = await _repo.GetRoleNamesAsync(user.Id);

		result.Should().Contain(role.Name);
	}
}
