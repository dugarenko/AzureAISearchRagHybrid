using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace AzureAISearchRagHybrid.Localization;

/// <summary>
/// Dostarcza instancje <see cref="IStringLocalizer{T}"/> budowane bez kontenera DI.
/// Przeznaczony dla kontekstów statycznych (np. klasy domenowe, inicjalizatory pól statycznych),
/// gdzie wstrzykiwanie przez konstruktor nie jest możliwe.
/// </summary>
public static class StaticLocalizer
{
	/// <summary>
	/// Fabryka lokalizatorów oparta na <see cref="ResourceManagerStringLocalizerFactory"/>.
	/// Używa <see cref="NullLoggerFactory"/>, ponieważ logowanie nie jest wymagane w kontekście statycznym.
	/// </summary>
	private static readonly IStringLocalizerFactory _factory =
		new ResourceManagerStringLocalizerFactory(
			new OptionsWrapper<LocalizationOptions>(new()),
			NullLoggerFactory.Instance);

	/// <summary>
	/// Lokalizator odczytujący zasoby bezpośrednio przez <see cref="ResourceManager"/> dla konkretnej kultury,
	/// bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> bieżącego wątku.
	/// </summary>
	/// <param name="resourceManager">Menedżer zasobów klasy <c>.resx</c>, np. <c>LogMessages.ResourceManager</c>.</param>
	/// <param name="culture">Kultura, dla której zwracane są tłumaczenia.</param>
	private sealed class CultureBoundLocalizer(ResourceManager resourceManager, CultureInfo culture) : IStringLocalizer
	{
		/// <summary>Zwraca zlokalizowany ciąg dla podanego klucza.</summary>
		/// <param name="name">Klucz zasobu.</param>
		/// <returns><see cref="LocalizedString"/> z wartością zasobu lub kluczem, gdy zasób nie istnieje.</returns>
		public LocalizedString this[string name]
		{
			get
			{
				var value = resourceManager.GetString(name, culture);
				return new LocalizedString(name, value ?? name, resourceNotFound: value is null);
			}
		}

		/// <summary>Zwraca zlokalizowany i sformatowany ciąg dla podanego klucza.</summary>
		/// <param name="name">Klucz zasobu.</param>
		/// <param name="arguments">Argumenty formatowania przekazywane do <see cref="string.Format(IFormatProvider, string, object[])"/>.</param>
		/// <returns>
		/// <see cref="LocalizedString"/> z wartością zasobu po podstawieniu argumentów lub kluczem, gdy zasób nie istnieje.
		/// Gdy wartość zawiera named placeholders (np. <c>{Email}</c>) niekompatybilne z <see cref="string.Format"/>,
		/// zwracany jest surowy szablon bez podstawienia.
		/// </returns>
		public LocalizedString this[string name, params object[] arguments]
		{
			get
			{
				var value = resourceManager.GetString(name, culture);
				if (value is null)
					return new LocalizedString(name, name, resourceNotFound: true);

				try
				{
					var formatted = string.Format(culture, value, arguments);
					return new LocalizedString(name, formatted, resourceNotFound: false);
				}
				catch (FormatException)
				{
					// Named placeholders ({Email}) są niekompatybilne z string.Format —
					// zwróć surowy szablon zamiast rzucać wyjątek
					return new LocalizedString(name, value, resourceNotFound: false);
				}
			}
		}

		/// <summary>Zwraca wszystkie zlokalizowane ciągi dla bieżącej kultury.</summary>
		/// <param name="includeParentCultures">
		/// Gdy <see langword="true"/>, uwzględnia zasoby z kultur nadrzędnych (np. <c>en</c> dla <c>en-US</c>).
		/// </param>
		/// <returns>Sekwencja <see cref="LocalizedString"/> ze wszystkich wpisów zestawu zasobów.</returns>
		public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
		{
			var resourceSet = resourceManager.GetResourceSet(culture, createIfNotExists: true, tryParents: includeParentCultures);
			if (resourceSet is null) yield break;

			foreach (DictionaryEntry entry in resourceSet)
				if (entry.Key is string key)
					yield return new LocalizedString(key, entry.Value?.ToString() ?? key);
		}
	}

	/// <summary>
	/// Zwraca lokalizator dla podanego zasobu <typeparamref name="T"/>.
	/// </summary>
	/// <typeparam name="T">Klasa zasobu <c>.resx</c>, np. <c>LogMessages</c>.</typeparam>
	/// <returns>Instancja <see cref="IStringLocalizer{T}"/> oparta na <see cref="ResourceManagerStringLocalizerFactory"/>.</returns>
	/// <example>
	/// <code>var loc = StaticLocalizer.For&lt;LogMessages&gt;();</code>
	/// </example>
	public static IStringLocalizer<T> For<T>() where T : class
		=> new StringLocalizer<T>(_factory);

	/// <summary>
	/// Zwraca lokalizator odczytujący zasoby dla konkretnej kultury,
	/// bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> wątku.
	/// </summary>
	/// <param name="resourceManager">
	/// Statyczna właściwość <c>ResourceManager</c> klasy zasobu, np. <c>LogMessages.ResourceManager</c>.
	/// </param>
	/// <param name="cultureName">Nazwa kultury, np. <c>"en"</c>, <c>"pl"</c>, <c>"de"</c>.</param>
	/// <returns>Instancja <see cref="IStringLocalizer"/> zwracająca tłumaczenia dla podanej kultury.</returns>
	/// <exception cref="CultureNotFoundException">Gdy <paramref name="cultureName"/> jest nieprawidłową nazwą kultury.</exception>
	/// <example>
	/// <code>var loc = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "pl");</code>
	/// </example>
	public static IStringLocalizer ForCulture(ResourceManager resourceManager, string cultureName)
		=> new CultureBoundLocalizer(resourceManager, new CultureInfo(cultureName));

	/// <summary>
	/// Zwraca lokalizator odczytujący zasoby dla konkretnej kultury,
	/// bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> wątku.
	/// </summary>
	/// <param name="resourceManager">
	/// Statyczna właściwość <c>ResourceManager</c> klasy zasobu, np. <c>LogMessages.ResourceManager</c>.
	/// </param>
	/// <param name="culture">Obiekt <see cref="CultureInfo"/> określający kulturę tłumaczenia.</param>
	/// <returns>Instancja <see cref="IStringLocalizer"/> zwracająca tłumaczenia dla podanej kultury.</returns>
	public static IStringLocalizer ForCulture(ResourceManager resourceManager, CultureInfo culture)
		=> new CultureBoundLocalizer(resourceManager, culture);
}

/// <summary>
/// Metody rozszerzające <see cref="ResourceManager"/> o tworzenie lokalizatora dla konkretnej kultury.
/// </summary>
public static class ResourceManagerExtensions
{
	/// <summary>
	/// Zwraca lokalizator odczytujący zasoby dla konkretnej kultury,
	/// bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> wątku.
	/// </summary>
	/// <param name="resourceManager">Menedżer zasobów klasy <c>.resx</c>, np. <c>LogMessages.ResourceManager</c>.</param>
	/// <param name="cultureName">Nazwa kultury, np. <c>"en"</c>, <c>"pl"</c>, <c>"de"</c>.</param>
	/// <returns>Instancja <see cref="IStringLocalizer"/> zwracająca tłumaczenia dla podanej kultury.</returns>
	/// <exception cref="CultureNotFoundException">Gdy <paramref name="cultureName"/> jest nieprawidłową nazwą kultury.</exception>
	/// <example>
	/// <code>LogMessages.ResourceManager.ForCulture("pl")[nameof(LogMessages.Import_JobStarted)]</code>
	/// </example>
	public static IStringLocalizer ForCulture(this ResourceManager resourceManager, string cultureName)
		=> StaticLocalizer.ForCulture(resourceManager, new CultureInfo(cultureName));

	/// <summary>
	/// Zwraca lokalizator odczytujący zasoby dla konkretnej kultury,
	/// bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> wątku.
	/// </summary>
	/// <param name="resourceManager">Menedżer zasobów klasy <c>.resx</c>, np. <c>LogMessages.ResourceManager</c>.</param>
	/// <param name="culture">Obiekt <see cref="CultureInfo"/> określający kulturę tłumaczenia.</param>
	/// <returns>Instancja <see cref="IStringLocalizer"/> zwracająca tłumaczenia dla podanej kultury.</returns>
	public static IStringLocalizer ForCulture(this ResourceManager resourceManager, CultureInfo culture)
		=> StaticLocalizer.ForCulture(resourceManager, culture);

	/// <summary>
	/// Asynchronicznie pobiera kulturę z <see cref="ILogLocalizationService"/> i zwraca lokalizator
	/// odczytujący zasoby dla tej kultury, bez modyfikowania <see cref="CultureInfo.CurrentUICulture"/> wątku.
	/// </summary>
	/// <param name="resourceManager">Menedżer zasobów klasy <c>.resx</c>, np. <c>LogMessages.ResourceManager</c>.</param>
	/// <param name="logLocalizationService">Serwis dostarczający kulturę skonfigurowaną w ustawieniach aplikacji (<c>LogLanguage</c>).</param>
	/// <param name="cancellationToken">Token anulowania operacji.</param>
	/// <returns>Instancja <see cref="IStringLocalizer"/> zwracająca tłumaczenia dla kultury pobranej z ustawień.</returns>
	/// <example>
	/// <code>var loc = await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken);</code>
	/// </example>
	public static async Task<IStringLocalizer> ForCulture(this ResourceManager resourceManager,
		ILogLocalizationService logLocalizationService, CancellationToken cancellationToken)
	{
		var culture = await logLocalizationService.GetCultureAsync(cancellationToken);
		return StaticLocalizer.ForCulture(resourceManager, culture);
	}
}
