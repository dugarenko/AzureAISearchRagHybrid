using AzureAISearchRagHybrid.Application.Chat.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Chat;

public partial class SendMessageCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: "Co to jest Azure AI Search?"));
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_QuestionAtMaxLength_ShouldPass()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: new string('a', 4000)));
		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ConversationIdOne_ShouldPass()
	{
		var result = _validator.Validate(new SendMessageCommand(ConversationId: 1, Question: "Pytanie?"));
		result.IsValid.Should().BeTrue();
	}
}
