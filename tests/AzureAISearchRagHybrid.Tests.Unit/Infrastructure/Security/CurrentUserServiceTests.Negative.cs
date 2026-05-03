using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class CurrentUserServiceTests
{
	[Fact]
	public void UserId_WhenNoHttpContext_ReturnsNull()
	{
		SetupUser(null);
		CreateSut().UserId.Should().BeNull();
	}

	[Fact]
	public void IsAuthenticated_WhenNoHttpContext_ReturnsFalse()
	{
		SetupUser(null);
		CreateSut().IsAuthenticated.Should().BeFalse();
	}

	[Fact]
	public void Email_WhenNoHttpContext_ReturnsNull()
	{
		SetupUser(null);
		CreateSut().Email.Should().BeNull();
	}

	[Fact]
	public void UserId_WhenClaimMissing_ReturnsNull()
	{
		SetupUser(BuildPrincipal(email: "a@b.com"));
		CreateSut().UserId.Should().BeNull();
	}

	[Fact]
	public void UserId_WhenClaimNotNumeric_ReturnsNull()
	{
		var principal = new ClaimsPrincipal(new ClaimsIdentity(
			[new Claim(ClaimTypes.NameIdentifier, "not-a-number")]));
		SetupUser(principal);
		CreateSut().UserId.Should().BeNull();
	}

	[Fact]
	public void Email_WhenClaimMissing_ReturnsNull()
	{
		SetupUser(BuildPrincipal(userId: 1));
		CreateSut().Email.Should().BeNull();
	}

	[Fact]
	public void DisplayName_WhenClaimMissing_ReturnsNull()
	{
		SetupUser(BuildPrincipal(userId: 1));
		CreateSut().DisplayName.Should().BeNull();
	}

	[Fact]
	public void IsAuthenticated_WhenUnauthenticatedIdentity_ReturnsFalse()
	{
		// No authentication type → not authenticated
		var principal = new ClaimsPrincipal(new ClaimsIdentity());

		var contextMock = new Mock<HttpContext>();
		contextMock.Setup(c => c.User).Returns(principal);
		contextMock.Setup(c => c.Connection).Returns(Mock.Of<ConnectionInfo>());
		_accessorMock.Setup(a => a.HttpContext).Returns(contextMock.Object);

		CreateSut().IsAuthenticated.Should().BeFalse();
	}

	[Fact]
	public void IsInRole_WhenRoleNotAssigned_ReturnsFalse()
	{
		SetupUser(BuildPrincipal(roles: ["User"]));
		CreateSut().IsInRole("Admin").Should().BeFalse();
	}

	[Fact]
	public void IsInRole_WhenNoHttpContext_ReturnsFalse()
	{
		SetupUser(null);
		CreateSut().IsInRole("Admin").Should().BeFalse();
	}

	[Fact]
	public void Roles_WhenNoRoles_ReturnsEmpty()
	{
		SetupUser(BuildPrincipal(userId: 1));
		CreateSut().Roles.Should().BeEmpty();
	}

	[Fact]
	public void Roles_WhenNoHttpContext_ReturnsEmpty()
	{
		SetupUser(null);
		CreateSut().Roles.Should().BeEmpty();
	}
}
