using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin;

public partial class UpdateRagSettingsValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var command = ValidCommand();

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkSizeAtMinimum_ShouldPass()
	{
		var command = ValidCommand() with { ChunkSize = 100, ChunkOverlap = 10 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkSizeAtMaximum_ShouldPass()
	{
		var command = ValidCommand() with { ChunkSize = 4000, ChunkOverlap = 64 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ChunkOverlapZero_ShouldPass()
	{
		var command = ValidCommand() with { ChunkSize = 512, ChunkOverlap = 0 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TopKAtMaximum_ShouldPass()
	{
		var command = ValidCommand() with { TopK = 20 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TemperatureAtMinimum_ShouldPass()
	{
		var command = ValidCommand() with { Temperature = 0.0m };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_TemperatureAtMaximum_ShouldPass()
	{
		var command = ValidCommand() with { Temperature = 2.0m };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_MaxTokensAtMinimum_ShouldPass()
	{
		var command = ValidCommand() with { MaxTokens = 100 };

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}
}
