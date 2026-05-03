namespace AzureAISearchRagHybrid.Core.Configuration;

/// <summary>
/// Opcje konfiguracji tokenów aktywacji konta.
/// Uzupełniane z sekcji konfiguracyjnej "Email".
/// </summary>
public sealed class ActivationTokenOptions
{
	/// <summary>Czas ważności tokenu aktywacyjnego w godzinach (domyślnie 24).</summary>
	public int ExpiryHours { get; set; } = 24;
}
