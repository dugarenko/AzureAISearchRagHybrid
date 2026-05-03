using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Common;

public partial class ResultTests
{
	[Fact]
	public void Success_ShouldCreateSuccessResult()
	{
		var result = Result.Success(42);

		result.IsSuccess.Should().BeTrue();
		result.IsFailure.Should().BeFalse();
		result.Value.Should().Be(42);
	}

	[Fact]
	public void Success_WithStringValue_ShouldStoreValue()
	{
		var result = Result.Success("hello");

		result.IsSuccess.Should().BeTrue();
		result.Value.Should().Be("hello");
	}

	[Fact]
	public void Success_ValueOrDefault_ShouldReturnValue()
	{
		var result = Result.Success(99);

		result.ValueOrDefault.Should().Be(99);
	}

	[Fact]
	public void Failure_ShouldCreateFailureResult()
	{
		var error = Error.NotFound("Test", 1);

		var result = Result.Failure<int>(error);

		result.IsFailure.Should().BeTrue();
		result.IsSuccess.Should().BeFalse();
		result.Error.Should().Be(error);
	}

	[Fact]
	public void Failure_ValueOrDefault_ShouldReturnDefault()
	{
		var error = Error.NotFound("Test", 1);

		var result = Result.Failure<int>(error);

		result.ValueOrDefault.Should().Be(default);
	}

	[Fact]
	public void Failure_AccessValue_ShouldThrowInvalidOperationException()
	{
		var error = Error.NotFound("Test", 1);
		var result = Result.Failure<int>(error);

		var act = () => result.Value;

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void NonGeneric_Success_ShouldBeSuccessful()
	{
		var result = Result.Success();

		result.IsSuccess.Should().BeTrue();
		result.Error.Should().Be(Error.None);
	}

	[Fact]
	public void NonGeneric_Failure_ShouldBeFailure()
	{
		var error = Error.ValidationFailed("Invalid input");

		var result = Result.Failure(error);

		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(error);
	}

	[Fact]
	public void Combine_AllSuccess_ShouldReturnSuccess()
	{
		var r1 = Result.Success();
		var r2 = Result.Success();

		var combined = Result.Combine(r1, r2);

		combined.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public void Combine_WithOneFailure_ShouldReturnFirstFailure()
	{
		var error = Error.ValidationFailed("Bad data");
		var r1 = Result.Success();
		var r2 = Result.Failure(error);
		var r3 = Result.Success();

		var combined = Result.Combine(r1, r2, r3);

		combined.IsFailure.Should().BeTrue();
		combined.Error.Should().Be(error);
	}

	[Fact]
	public void Map_OnSuccess_ShouldTransformValue()
	{
		var result = Result.Success(5);

		var mapped = result.Map(x => x * 2);

		mapped.IsSuccess.Should().BeTrue();
		mapped.Value.Should().Be(10);
	}

	[Fact]
	public void Map_OnFailure_ShouldPropagateError()
	{
		var error = Error.NotFound("Entity", 1);
		var result = Result.Failure<int>(error);

		var mapped = result.Map(x => x.ToString());

		mapped.IsFailure.Should().BeTrue();
		mapped.Error.Should().Be(error);
	}

	[Fact]
	public void OnSuccess_WhenSuccess_ShouldInvokeAction()
	{
		var result = Result.Success(7);
		int captured = 0;

		result.OnSuccess(v => captured = v);

		captured.Should().Be(7);
	}

	[Fact]
	public void OnFailure_WhenFailure_ShouldInvokeAction()
	{
		var error = Error.InternalServerError;
		var result = Result.Failure<int>(error);
		Error? captured = null;

		result.OnFailure(e => captured = e);

		captured.Should().Be(error);
	}

	[Fact]
	public void ImplicitOperator_FromNonNullValue_ShouldCreateSuccess()
	{
		Result<string> result = "implicit";

		result.IsSuccess.Should().BeTrue();
		result.Value.Should().Be("implicit");
	}

	[Fact]
	public void ImplicitOperator_FromNull_ShouldCreateFailureWithNullValue()
	{
		Result<string> result = (string)null!;

		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(Error.NullValue);
	}
}
