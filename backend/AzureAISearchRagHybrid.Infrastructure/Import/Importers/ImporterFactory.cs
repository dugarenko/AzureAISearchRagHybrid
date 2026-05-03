using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Import.Importers;

/// <summary>
/// Fabryka importerów źródeł danych, wybierająca odpowiednią implementację <see cref="ISourceImporter"/>
/// na podstawie nazwy typu źródła danych.
/// </summary>
public class ImporterFactory
{
	private readonly IEnumerable<ISourceImporter> _importers;
	private readonly IStringLocalizer<ErrorMessages> _errLocalizer;

	/// <summary>
	/// Inicjalizuje fabrykę importerów.
	/// </summary>
	/// <param name="importers">Kolekcja wszystkich zarejestrowanych importerów.</param>
	/// <param name="errLocalizer">Lokalizator komunikatów błędów.</param>
	public ImporterFactory(IEnumerable<ISourceImporter> importers, IStringLocalizer<ErrorMessages> errLocalizer)
	{
		_importers = importers;
		_errLocalizer = errLocalizer;
	}

	/// <summary>
	/// Zwraca importer obsługujący podany typ źródła danych.
	/// </summary>
	/// <param name="typeName">Nazwa typu źródła danych (np. <c>Manual</c>).</param>
	/// <returns>Pasująca implementacja <see cref="ISourceImporter"/>.</returns>
	/// <exception cref="NotSupportedException">Rzucany, gdy brak importera dla podanego typu.</exception>
	public ISourceImporter GetImporter(string typeName)
	{
		return _importers.FirstOrDefault(i => i.SupportedTypeName == typeName)
			?? throw new NotSupportedException(_errLocalizer[nameof(ErrorMessages.ImporterFactory_NoImporterForType), typeName]);
	}
}
