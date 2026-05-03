using AzureAISearchRagHybrid.Application.Chat.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Chat;

public partial class SendMessageCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyQuestion_ShouldFail()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: ""));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().ContainSingle(e => e.PropertyName == "Question");
	}

	[Fact]
	public void Validate_WhitespaceQuestion_ShouldFail()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: "   "));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Question");
	}

	[Fact]
	public void Validate_QuestionTooLong_ShouldFail()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: new string('a', 4001)));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Question");
	}

	[Fact]
	public void Validate_ConversationIdZero_ShouldFail()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 0, Question: "Test?"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ConversationId");
	}

	[Fact]
	public void Validate_NegativeConversationId_ShouldFail()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: -1, Question: "Test?"));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ConversationId");
	}

	[Fact]
	public void Validate_BothFieldsInvalid_ShouldReturnMultipleErrors()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 0, Question: ""));
		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
