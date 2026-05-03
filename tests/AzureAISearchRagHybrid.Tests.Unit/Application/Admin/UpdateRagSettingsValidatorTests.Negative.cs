using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin;

public partial class UpdateRagSettingsValidatorTests
{
	[Fact]
	public void Validate_EmptyName_ShouldFail()
	{
		var command = ValidCommand() with { Name = "" };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_NameTooLong_ShouldFail()
	{
		var command = ValidCommand() with { Name = new string('x', 201) };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_ChunkSizeBelowMinimum_ShouldFail()
	{
		var command = ValidCommand() with { ChunkSize = 99, ChunkOverlap = 10 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkSize");
	}

	[Fact]
	public void Validate_ChunkSizeAboveMaximum_ShouldFail()
	{
		var command = ValidCommand() with { ChunkSize = 4001 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkSize");
	}

	[Fact]
	public void Validate_ChunkOverlapEqualToChunkSize_ShouldFail()
	{
		var command = ValidCommand() with { ChunkSize = 512, ChunkOverlap = 512 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_ChunkOverlapGreaterThanChunkSize_ShouldFail()
	{
		var command = ValidCommand() with { ChunkSize = 200, ChunkOverlap = 300 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_ChunkOverlapAbove500_ShouldFail()
	{
		var command = ValidCommand() with { ChunkSize = 4000, ChunkOverlap = 501 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_TopKZero_ShouldFail()
	{
		var command = ValidCommand() with { TopK = 0 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "TopK");
	}

	[Fact]
	public void Validate_TopKAboveMaximum_ShouldFail()
	{
		var command = ValidCommand() with { TopK = 21 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "TopK");
	}

	[Fact]
	public void Validate_TemperatureNegative_ShouldFail()
	{
		var command = ValidCommand() with { Temperature = -0.1m };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Temperature");
	}

	[Fact]
	public void Validate_TemperatureAboveMaximum_ShouldFail()
	{
		var command = ValidCommand() with { Temperature = 2.1m };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Temperature");
	}

	[Fact]
	public void Validate_MaxTokensBelowMinimum_ShouldFail()
	{
		var command = ValidCommand() with { MaxTokens = 99 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "MaxTokens");
	}

	[Fact]
	public void Validate_EmptyEmbeddingModel_ShouldFail()
	{
		var command = ValidCommand() with { EmbeddingModelId = 0 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "EmbeddingModelId");
	}

	[Fact]
	public void Validate_EmptyChatModel_ShouldFail()
	{
		var command = ValidCommand() with { ChatModelId = 0 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChatModelId");
	}

	[Fact]
	public void Validate_EmptySearchIndexId_ShouldFail()
	{
		var command = ValidCommand() with { SearchIndexId = 0 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SearchIndexId");
	}
}
