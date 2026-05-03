namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Dostarcza informacji o aktualnie uwierzytelnionym użytkowniku.
/// Implementowany w warstwie infrastruktury/web za pomocą HttpContext.
/// </summary>
public interface ICurrentUserService
{
	/// <summary>
	/// Identyfikator aktualnego użytkownika w bazie danych. Null dla nieuwierzytelnionych żądań.
	/// </summary>
	int? UserId { get; }

	/// <summary>
	/// Adres e-mail aktualnego użytkownika. Null dla nieuwierzytelnionych żądań.
	/// </summary>
	string? Email { get; }

	/// <summary>
	/// Wyświetlana nazwa (pełne imię i nazwisko lub login) aktualnego użytkownika.
	/// </summary>
	string? DisplayName { get; }

	/// <summary>
	/// Określa, czy bieżące żądanie jest uwierzytelnione.
	/// </summary>
	bool IsAuthenticated { get; }

	/// <summary>
	/// Zwraca true, jeśli aktualny użytkownik ma podaną rolę.
	/// </summary>
	bool IsInRole(string role);

	/// <summary>
	/// Wszystkie role przypisane do aktualnego użytkownika.
	/// </summary>
	IReadOnlyList<string> Roles { get; }

	/// <summary>
	/// Adres IP klienta wykonującego bieżące żądanie.
	/// </summary>
	string? IpAddress { get; }
}
