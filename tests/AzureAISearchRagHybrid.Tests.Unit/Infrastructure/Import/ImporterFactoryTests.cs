using AzureAISearchRagHybrid.Infrastructure.Import.Importers;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class ImporterFactoryTests
{
	private readonly Mock<IStringLocalizer<ErrorMessages>> _localizerMock = new();

	public ImporterFactoryTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));
	}

	private static Mock<ISourceImporter> BuildImporterMock(string typeName)
	{
		var mock = new Mock<ISourceImporter>();
		mock.Setup(i => i.SupportedTypeName).Returns(typeName);
		return mock;
	}
}
