using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class CreateRagSettingsCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyName_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Name = "" });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_NameTooLong_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 201) });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Name");
	}

	[Fact]
	public void Validate_ChunkSizeBelowMinimum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 99, ChunkOverlap = 10 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkSize");
	}

	[Fact]
	public void Validate_ChunkSizeAboveMaximum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 4001 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkSize");
	}

	[Fact]
	public void Validate_ChunkOverlapEqualToChunkSize_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 512, ChunkOverlap = 512 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_ChunkOverlapAbove500_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 4000, ChunkOverlap = 501 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_ChunkOverlapNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkOverlap = -1 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChunkOverlap");
	}

	[Fact]
	public void Validate_TopKZero_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { TopK = 0 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "TopK");
	}

	[Fact]
	public void Validate_TopKAboveMaximum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { TopK = 21 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "TopK");
	}

	[Fact]
	public void Validate_TemperatureNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Temperature = -0.1m });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Temperature");
	}

	[Fact]
	public void Validate_TemperatureAboveMaximum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { Temperature = 2.1m });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Temperature");
	}

	[Fact]
	public void Validate_MaxTokensBelowMinimum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { MaxTokens = 99 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "MaxTokens");
	}

	[Fact]
	public void Validate_MaxTokensAboveMaximum_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { MaxTokens = 16001 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "MaxTokens");
	}

	[Fact]
	public void Validate_EmbeddingModelIdZero_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { EmbeddingModelId = 0 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "EmbeddingModelId");
	}

	[Fact]
	public void Validate_EmbeddingModelIdNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { EmbeddingModelId = -1 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "EmbeddingModelId");
	}

	[Fact]
	public void Validate_ChatModelIdZero_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChatModelId = 0 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChatModelId");
	}

	[Fact]
	public void Validate_ChatModelIdNegative_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { ChatModelId = -1 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "ChatModelId");
	}

	[Fact]
	public void Validate_SearchIndexIdZero_ShouldFail()
	{
		var result = _validator.Validate(ValidCommand() with { SearchIndexId = 0 });

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "SearchIndexId");
	}

	[Fact]
	public void Validate_AllFieldsInvalid_ShouldReturnMultipleErrors()
	{
		var cmd = ValidCommand() with
		{
			Name = "",
			ChunkSize = 0,
			ChunkOverlap = -1,
			TopK = 0,
			Temperature = -1m,
			MaxTokens = 0,
			EmbeddingModelId = 0,
			ChatModelId = 0,
			SearchIndexId = 0
		};
		var result = _validator.Validate(cmd);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().HaveCountGreaterThan(1);
	}
}
