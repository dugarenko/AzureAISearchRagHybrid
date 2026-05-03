namespace AzureAISearchRagHybrid.Core.Entities;

/// <summary>
/// Typ wartości ustawienia aplikacji.
/// Decyduje o walidacji po stronie serwera oraz rodzaju kontrolki UI w panelu administracyjnym.
/// </summary>
public enum ApplicationSettingValueType
{
	/// <summary>Dowolny ciąg znaków (max 500 znaków).</summary>
	String = 0,

	/// <summary>Wartość logiczna — "true" lub "false" (bez rozróżniania wielkości liter).</summary>
	Boolean = 1,

	/// <summary>Dodatnia liczba całkowita (> 0).</summary>
	Integer = 2,
}
