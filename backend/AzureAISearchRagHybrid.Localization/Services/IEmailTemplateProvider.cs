namespace AzureAISearchRagHybrid.Localization.Services;

/// <summary>
/// Dostarcza zlokalizowane szablony HTML e-maili osadzone jako zasoby projektu Localization.
/// Język jest wybierany na podstawie ustawienia LogLanguage z ApplicationSettings.
/// </summary>
public interface IEmailTemplateProvider
{
	/// <summary>
	/// Ładuje szablon HTML e-maila aktywacyjnego dla skonfigurowanego języka.
	/// Zastępuje placeholdery: {{FullName}}, {{ActivationUrl}}, {{ExpiryHours}}.
	/// </summary>
	Task<string> GetActivationEmailBodyAsync(
		string fullName,
		string activationUrl,
		int expiryHours,
		CancellationToken cancellationToken = default);
}
