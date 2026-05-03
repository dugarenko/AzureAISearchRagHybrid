using System.Globalization;

namespace AzureAISearchRagHybrid.Localization.Services;

/// <summary>
/// Dostarcza kulturę używaną do lokalizacji komunikatów logowania.
/// Język logów definiowany jest przez administratora w tabeli ApplicationSettings
/// pod kluczem <c>Logging:Language</c>.
/// </summary>
public interface ILogLocalizationService
{
	/// <summary>
	/// Zwraca kulturę dla logów. Jeśli ustawienie nie istnieje lub jest nieprawidłowe,
	/// zwraca <c>en</c> jako wartość domyślną.
	/// </summary>
	Task<CultureInfo> GetCultureAsync(CancellationToken cancellationToken = default);
}
