using Microsoft.AspNetCore.Builder;

namespace AzureAISearchRagHybrid.Localization.Extensions;

/// <summary>
/// Metody rozszerzające <see cref="IApplicationBuilder"/> o konfigurację lokalizacji żądań HTTP.
/// </summary>
public static class LocalizationExtensions
{
	/// <summary>Lista kultur obsługiwanych przez aplikację.</summary>
	public static readonly string[] SupportedCultures = ["pl", "en", "de"];

	/// <summary>Domyślna kultura aplikacji.</summary>
	public const string DefaultCulture = "pl";

	/// <summary>
	/// Konfiguruje middleware lokalizacji żądań z domyślną kulturą <c>pl</c>
	/// oraz obsługą języków: <c>pl</c>, <c>en</c>, <c>de</c>.
	/// </summary>
	public static IApplicationBuilder UseAppLocalization(this IApplicationBuilder app)
	{
		var localizationOptions = new RequestLocalizationOptions()
			.SetDefaultCulture(DefaultCulture)
			.AddSupportedCultures(SupportedCultures)
			.AddSupportedUICultures(SupportedCultures);

		app.UseRequestLocalization(localizationOptions);
		return app;
	}
}
