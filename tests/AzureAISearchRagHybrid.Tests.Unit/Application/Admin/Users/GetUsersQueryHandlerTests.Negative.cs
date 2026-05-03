using AzureAISearchRagHybrid.Application.Admin.Users.Queries;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.Users;

public partial class GetUsersQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetUsersQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}
}
