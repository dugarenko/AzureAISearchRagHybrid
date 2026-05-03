using AzureAISearchRagHybrid.Application.Common.Behaviors;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using FluentValidation;
using Moq;
using FvFailure = FluentValidation.Results.ValidationFailure;
using FvResult = FluentValidation.Results.ValidationResult;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Common;

public partial class ValidationBehaviorTests
{
	[Fact]
	public async Task Handle_ValidatorFails_ResultGeneric_ShouldReturnFailure()
	{
		var validator = new Mock<IValidator<ValidRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Value is required")]));

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([validator.Object]);

		var result = await sut.Handle(new ValidRequest(""), NextReturning(Result.Success("ok")), default);

		result.IsFailure.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidatorFails_ResultGeneric_ShouldNotCallNext()
	{
		var validator = new Mock<IValidator<ValidRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Required")]));

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([validator.Object]);
		var called = false;

		await sut.Handle(new ValidRequest(""), _ =>
		{
			called = true;
			return Task.FromResult(Result.Success("ok"));
		}, default);

		called.Should().BeFalse();
	}

	[Fact]
	public async Task Handle_ValidatorFails_ResultGeneric_ErrorShouldBeValidation()
	{
		var validator = new Mock<IValidator<ValidRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Required")]));

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([validator.Object]);

		var result = await sut.Handle(new ValidRequest(""), NextReturning(Result.Success("ok")), default);

		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_ValidatorFails_Result_ShouldReturnFailure()
	{
		var validator = new Mock<IValidator<ValidRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Required")]));

		var sut = new ValidationBehavior<ValidRequest, Result>([validator.Object]);

		var result = await sut.Handle(new ValidRequest(""), NextReturning(Result.Success()), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_ValidatorFails_NonResultResponse_ShouldThrowValidationException()
	{
		var validator = new Mock<IValidator<NonResultRequest>>();
		validator
			.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<NonResultRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Required")]));

		var sut = new ValidationBehavior<NonResultRequest, string>([validator.Object]);

		var act = () => sut.Handle(new NonResultRequest(""), NextReturning("ok"), default);

		await act.Should().ThrowAsync<ValidationException>();
	}

	[Fact]
	public async Task Handle_MultipleValidators_OneFails_ShouldReturnFailure()
	{
		var v1 = new Mock<IValidator<ValidRequest>>();
		var v2 = new Mock<IValidator<ValidRequest>>();
		v1.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default)).ReturnsAsync(new FvResult());
		v2.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<ValidRequest>>(), default))
			.ReturnsAsync(new FvResult([new FvFailure("Value", "Bad")]));

		var sut = new ValidationBehavior<ValidRequest, Result<string>>([v1.Object, v2.Object]);

		var result = await sut.Handle(new ValidRequest("x"), NextReturning(Result.Success("ok")), default);

		result.IsFailure.Should().BeTrue();
	}
}
