using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ApiControllerBaseTests
{
	[Fact]
	public void HandleResult_Generic_Success_ShouldReturnOkWithValue()
	{
		var result = Result.Success("hello");

		var actionResult = _controller.InvokeHandleResult(result);

		var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
		ok.Value.Should().Be("hello");
	}

	[Fact]
	public void HandleResult_NonGeneric_Success_ShouldReturnNoContent()
	{
		var result = Result.Success();

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<NoContentResult>();
	}

	[Fact]
	public void HandleCreatedResult_Success_ShouldReturnCreatedAtAction()
	{
		var result = Result.Success(42);

		var actionResult = _controller.InvokeHandleCreatedResult(result, "GetById", new { id = 42 });

		actionResult.Should().BeOfType<CreatedAtActionResult>();
	}

}
