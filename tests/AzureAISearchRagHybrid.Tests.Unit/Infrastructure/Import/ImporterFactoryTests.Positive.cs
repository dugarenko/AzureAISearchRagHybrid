using AzureAISearchRagHybrid.Infrastructure.Import.Importers;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class ImporterFactoryTests
{
	[Fact]
	public void GetImporter_KnownType_ShouldReturnMatchingImporter()
	{
		var manualMock = BuildImporterMock("Manual");
		var factory = new ImporterFactory(
			new[] { manualMock.Object },
			_localizerMock.Object);

		var importer = factory.GetImporter("Manual");

		importer.Should().BeSameAs(manualMock.Object);
	}

	[Fact]
	public void GetImporter_MultipleImporters_ShouldReturnCorrectOne()
	{
		var manualMock = BuildImporterMock("Manual");
		var azureMock = BuildImporterMock("AzureBlob");
		var factory = new ImporterFactory(
			new[] { manualMock.Object, azureMock.Object },
			_localizerMock.Object);

		var importer = factory.GetImporter("AzureBlob");

		importer.Should().BeSameAs(azureMock.Object);
	}
}
