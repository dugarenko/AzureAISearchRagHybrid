using AzureAISearchRagHybrid.Application.Common.Behaviors;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using FluentValidation;
using Moq;
using FvResult = FluentValidation.Results.ValidationResult;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public partial class ValidationBehaviorTests
{
	[Fact]
	public async Task Handle_NoValidators_ShouldCallNext()
	{
		var sut = new ValidationBehavior<ValidRequest, Result<string>>([]);
		var called = false;

		await sut.Handle(new ValidRequest("x"), _ =>
		{
			called = true;
			return Task.FromResult(Result.Success("ok"));
		}, default);

		called.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_NoValidators_ShouldReturnNextResult()
	{
		var sut = new ValidationBehavior<ValidRequest, Result<string>>([]);
		var expected = Result.Success("returned");

		var result = await sut.Handle(new ValidRequest("x"), NextReturning(expected), default);

		result.Should().Be(expected);
	}

	[Fact]
	public async Task Handle_ValidatorPasses_ShouldCallNext()
	{
		var validator = new Mock<IValidator<ValidRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult());

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([validator.Object]);
		var called = false;

		await sut.Handle(new ValidRequest("x"), _ =>
		{
			called = true;
			return Task.FromResult(Result.Success("ok"));
		}, default);

		called.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_MultipleValidators_AllPass_ShouldCallNext()
	{
		var v1 = new Mock<IValidator<ValidRequest>>();
		var v2 = new Mock<IValidator<ValidRequest>>();
		v1.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default)).ReturnsAsync(new FvResult());
		v2.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default)).ReturnsAsync(new FvResult());

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([v1.Object, v2.Object]);
		var called = false;

		await sut.Handle(new ValidRequest("x"), _ =>
		{
			called = true;
			return Task.FromResult(Result.Success("ok"));
		}, default);

		called.Should().BeTrue();
	}
}
