using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Tests.Unit.Api;

public partial class ApiControllerBaseTests
{
	[Fact]
	public void HandleResult_Generic_NotFound_ShouldReturn404()
	{
		var result = Result.Failure<string>(Error.NotFound("User", 1));

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<NotFoundObjectResult>();
	}

	[Fact]
	public void HandleResult_Generic_Unauthorized_ShouldReturn401()
	{
		var result = Result.Failure<string>(Error.Unauthorized);

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<UnauthorizedObjectResult>();
	}

	[Fact]
	public void HandleResult_Generic_Conflict_ShouldReturn409()
	{
		var result = Result.Failure<string>(Error.AlreadyExists("User", "test@test.com"));

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<ConflictObjectResult>();
	}

	[Fact]
	public void HandleResult_Generic_InternalError_ShouldReturn500()
	{
		var result = Result.Failure<string>(Error.InternalServerError);

		var actionResult = _controller.InvokeHandleResult(result);

		var objectResult = actionResult.Should().BeOfType<ObjectResult>().Subject;
		objectResult.StatusCode.Should().Be(500);
	}

	[Fact]
	public void HandleResult_Generic_ValidationError_ShouldReturn400WithValidationProblem()
	{
		var validationError = new ValidationError("Email", "Email is required");
		var result = Result.Failure<string>(validationError);

		var actionResult = _controller.InvokeHandleResult(result);

		var bad = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
		var problem = bad.Value.Should().BeOfType<ValidationProblemDetails>().Subject;
		problem.Errors.Should().ContainKey("Email");
	}

	[Fact]
	public void HandleResult_Generic_GenericValidationError_ShouldReturn400WithProblemDetails()
	{
		var error = new Error("Validation.Failed", "Something went wrong", ErrorType.Validation);
		var result = Result.Failure<string>(error);

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<BadRequestObjectResult>();
	}

	[Fact]
	public void HandleResult_NonGeneric_Failure_ShouldReturnError()
	{
		var result = Result.Failure(Error.NotFound("User", 1));

		var actionResult = _controller.InvokeHandleResult(result);

		actionResult.Should().BeOfType<NotFoundObjectResult>();
	}

	[Fact]
	public void HandleCreatedResult_Failure_ShouldReturnError()
	{
		var result = Result.Failure<int>(Error.AlreadyExists("Resource", "key"));

		var actionResult = _controller.InvokeHandleCreatedResult(result, "GetById", null);

		actionResult.Should().BeOfType<ConflictObjectResult>();
	}

	[Fact]
	public void HandleResult_ValidationError_MultipleMessagesForSameProperty_ShouldMergeMessages()
	{
		var failures = new[]
		{
			new ValidationFailure("Email", "Email is required"),
			new ValidationFailure("Email", "Email format is invalid")
		};
		var validationError = new ValidationError(failures);
		var result = Result.Failure<string>(validationError);

		var actionResult = _controller.InvokeHandleResult(result);

		var bad = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
		var problem = bad.Value.Should().BeOfType<ValidationProblemDetails>().Subject;
		problem.Errors["Email"].Should().HaveCount(2);
	}
}
