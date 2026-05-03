using AzureAISearchRagHybrid.Infrastructure.Import.Importers;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class ImporterFactoryTests
{
	[Fact]
	public void GetImporter_UnknownType_ShouldThrowNotSupportedException()
	{
		var factory = new ImporterFactory(
			new[] { BuildImporterMock("Manual").Object },
			_localizerMock.Object);

		var act = () => factory.GetImporter("UnknownType");

		act.Should().Throw<NotSupportedException>();
	}

	[Fact]
	public void GetImporter_EmptyImporterList_ShouldThrowNotSupportedException()
	{
		var factory = new ImporterFactory(
			Enumerable.Empty<ISourceImporter>(),
			_localizerMock.Object);

		var act = () => factory.GetImporter("Manual");

		act.Should().Throw<NotSupportedException>();
	}

	[Fact]
	public void GetImporter_DifferentCase_ShouldThrowNotSupportedException()
	{
		var factory = new ImporterFactory(
			new[] { BuildImporterMock("Manual").Object },
			_localizerMock.Object);

		// SupportedTypeName matching is case-sensitive (uses ==)
		var act = () => factory.GetImporter("manual");

		act.Should().Throw<NotSupportedException>();
	}
}
