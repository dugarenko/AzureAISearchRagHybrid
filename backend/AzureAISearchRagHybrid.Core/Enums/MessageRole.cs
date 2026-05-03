namespace AzureAISearchRagHybrid.Core.Enums;

/// <summary>
/// Rola nadawcy wiadomości w konwersacji czatu.
/// </summary>
public enum MessageRole
{
	/// <summary>Wiadomość od użytkownika.</summary>
	User = 0,
	/// <summary>Odpowiedź modelu językowego.</summary>
	Assistant = 1,
	/// <summary>Instrukcja systemowa (prompt systemowy).</summary>
	System = 2
}
