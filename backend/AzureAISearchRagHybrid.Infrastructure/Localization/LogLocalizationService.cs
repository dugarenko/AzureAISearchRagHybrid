using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Extensions;
using AzureAISearchRagHybrid.Localization.Services;
using System.Globalization;

namespace AzureAISearchRagHybrid.Infrastructure.Localization;

/// <summary>
/// Implementacja serwisu lokalizacji logów, pobierająca kulturę językową
/// z ustawienia aplikacji o kluczu <c>LogLanguage</c>.
/// Wynik jest buforowany w pamięci przez czas życia instancji (Scoped).
/// </summary>
internal sealed class LogLocalizationService(IApplicationSettingRepository settings) : ILogLocalizationService
{
	private const string SettingKey = "LogLanguage";
	private const string FallbackCulture = LocalizationExtensions.DefaultCulture;

	private CultureInfo? _cachedCulture;

	/// <summary>
	/// Zwraca kulturę językową dla logów. Przy pierwszym wywołaniu odczytuje wartość
	/// z bazy danych i buforuje ją w pamięci.
	/// </summary>
	public async Task<CultureInfo> GetCultureAsync(CancellationToken cancellationToken = default)
	{
		if (_cachedCulture is not null)
			return _cachedCulture;

		var setting = await settings.GetByKeyAsync(SettingKey, cancellationToken);
		_cachedCulture = Resolve(setting?.Value);
		return _cachedCulture;
	}

	private static CultureInfo Resolve(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return new CultureInfo(FallbackCulture);

		try
		{
			return new CultureInfo(value);
		}
		catch (CultureNotFoundException)
		{
			return new CultureInfo(FallbackCulture);
		}
	}
}
