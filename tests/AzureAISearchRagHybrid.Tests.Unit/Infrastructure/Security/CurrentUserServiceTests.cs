using AzureAISearchRagHybrid.Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Security;

public partial class CurrentUserServiceTests
{
	private readonly Mock<IHttpContextAccessor> _accessorMock = new();

	private CurrentUserService CreateSut()
	{
		return new CurrentUserService(_accessorMock.Object);
	}

	private void SetupUser(ClaimsPrincipal? principal, bool authenticated = true)
	{
		if (principal is null)
		{
			_accessorMock.Setup(a => a.HttpContext).Returns((HttpContext?)null);
			return;
		}

		var identity = new ClaimsIdentity(
			principal.Claims,
			authenticated ? "Bearer" : null);
		var user = new ClaimsPrincipal(identity);

		var contextMock = new Mock<HttpContext>();
		contextMock.Setup(c => c.User).Returns(user);
		contextMock.Setup(c => c.Connection).Returns(Mock.Of<ConnectionInfo>(ci =>
			ci.RemoteIpAddress == System.Net.IPAddress.Parse("127.0.0.1")));

		_accessorMock.Setup(a => a.HttpContext).Returns(contextMock.Object);
	}

	private static ClaimsPrincipal BuildPrincipal(
		int? userId = null,
		string? email = null,
		string? name = null,
		IEnumerable<string>? roles = null)
	{
		var claims = new List<Claim>();
		if (userId.HasValue)
		{
			claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
		}
		if (email != null)
		{
			claims.Add(new Claim(ClaimTypes.Email, email));
		}
		if (name != null)
		{
			claims.Add(new Claim(ClaimTypes.Name, name));
		}
		foreach (var role in roles ?? [])
		{
			claims.Add(new Claim(ClaimTypes.Role, role));
		}

		return new ClaimsPrincipal(new ClaimsIdentity(claims));
	}
}
