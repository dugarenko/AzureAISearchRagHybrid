using AzureAISearchRagHybrid.Application.Admin.Users.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class GetUsersQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_usersMock.Setup(r => r.GetAllAsync(1, 10, false, default))
			.ReturnsAsync(PagedResult<User>.Empty());

		var result = await _handler.Handle(new GetUsersQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UsersExist_ShouldReturnPagedDtos()
	{
		SetupAdminUser();
		var users = BuildPaged(
			BuildUser(1, "a@test.com"),
			BuildUser(2, "b@test.com", isActive: false));
		_usersMock.Setup(r => r.GetAllAsync(1, 10, false, default)).ReturnsAsync(users);

		var result = await _handler.Handle(new GetUsersQuery(), default);

		result.Value.Items.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_IncludeInactiveTrue_ShouldPassFlagToRepository()
	{
		SetupAdminUser();
		_usersMock.Setup(r => r.GetAllAsync(1, 10, true, default))
			.ReturnsAsync(PagedResult<User>.Empty());

		var result = await _handler.Handle(new GetUsersQuery { IncludeInactive = true }, default);

		result.IsSuccess.Should().BeTrue();
		_usersMock.Verify(r => r.GetAllAsync(1, 10, true, default), Times.Once);
	}
}
