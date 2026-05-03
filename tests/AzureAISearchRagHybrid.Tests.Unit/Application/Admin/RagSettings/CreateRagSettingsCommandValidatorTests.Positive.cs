using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class CreateRagSettingsCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand());

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkOverlapZero_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkOverlap = 0 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameAtMaxLength_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 200) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_NameOneChar_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Name = new string('x', 1) });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkSizeAtMinimum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 100, ChunkOverlap = 10 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkSizeAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 4000, ChunkOverlap = 64 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkOverlapAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { ChunkSize = 4000, ChunkOverlap = 500 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TopKAtMinimum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { TopK = 1 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TopKAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { TopK = 20 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TemperatureAtMinimum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Temperature = 0m });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TemperatureAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { Temperature = 2m });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_MaxTokensAtMinimum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { MaxTokens = 100 });

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_MaxTokensAtMaximum_ShouldPass()
	{
		var result = _validator.Validate(ValidCommand() with { MaxTokens = 16000 });

		result.IsValid.Should().BeTrue();
	}
}
