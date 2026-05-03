using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class CurrentUserServiceTests
{
	[Fact]
	public void UserId_WhenClaimPresent_ReturnsId()
	{
		SetupUser(BuildPrincipal(userId: 42));
		CreateSut().UserId.Should().Be(42);
	}

	[Fact]
	public void Email_WhenClaimPresent_ReturnsEmail()
	{
		SetupUser(BuildPrincipal(email: "user@test.com"));
		CreateSut().Email.Should().Be("user@test.com");
	}

	[Fact]
	public void DisplayName_WhenClaimPresent_ReturnsName()
	{
		SetupUser(BuildPrincipal(name: "Jan Kowalski"));
		CreateSut().DisplayName.Should().Be("Jan Kowalski");
	}

	[Fact]
	public void IsAuthenticated_WhenAuthenticatedIdentity_ReturnsTrue()
	{
		var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "1") };
		var identity = new ClaimsIdentity(claims, "Bearer");
		var principal = new ClaimsPrincipal(identity);

		var contextMock = new Mock<HttpContext>();
		contextMock.Setup(c => c.User).Returns(principal);
		contextMock.Setup(c => c.Connection).Returns(Mock.Of<ConnectionInfo>());
		_accessorMock.Setup(a => a.HttpContext).Returns(contextMock.Object);

		CreateSut().IsAuthenticated.Should().BeTrue();
	}

	[Fact]
	public void IsInRole_WhenRoleAssigned_ReturnsTrue()
	{
		SetupUser(BuildPrincipal(roles: ["Admin"]));
		CreateSut().IsInRole("Admin").Should().BeTrue();
	}

	[Fact]
	public void Roles_WhenMultipleRolesAssigned_ReturnsAll()
	{
		SetupUser(BuildPrincipal(roles: ["Admin", "User"]));
		CreateSut().Roles.Should().BeEquivalentTo(["Admin", "User"]);
	}
}
