using AzureAISearchRagHybrid.Api.Controllers;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ApiControllerBaseTests
{
	private readonly TestController _controller;

	public ApiControllerBaseTests()
	{
		var localizerMock = new Mock<IStringLocalizer<SharedResources>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		var services = new ServiceCollection();
		services.AddSingleton(localizerMock.Object);
		services.AddSingleton(new Mock<IStringLocalizer<ApiMessages>>().Object);
		services.AddSingleton(new Mock<MediatR.IMediator>().Object);

		var httpContext = new DefaultHttpContext
		{
			RequestServices = services.BuildServiceProvider()
		};

		_controller = new TestController
		{
			ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			}
		};
	}

	private sealed class TestController : ApiControllerBase
	{
		public IActionResult InvokeHandleResult<T>(Result<T> result) => HandleResult(result);
		public IActionResult InvokeHandleResult(Result result) => HandleResult(result);
		public IActionResult InvokeHandleCreatedResult<T>(Result<T> result, string action, object? routeValues)
			=> HandleCreatedResult(result, action, routeValues);
	}
}
