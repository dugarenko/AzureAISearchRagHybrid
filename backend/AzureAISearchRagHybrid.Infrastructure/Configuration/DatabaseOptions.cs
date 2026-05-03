namespace AzureAISearchRagHybrid.Infrastructure.Configuration;

/// <summary>
/// Opcje konfiguracyjne połączenia z bazą danych SQL Server.
/// Sekcja konfiguracyjna: <c>Database</c>.
/// </summary>
public class DatabaseOptions
{
	/// <summary>Nazwa sekcji konfiguracyjnej w pliku appsettings.json.</summary>
	public const string SectionName = "Database";

	/// <summary>Limit czasu wykonania polecenia SQL wyrażony w sekundach.</summary>
	public int CommandTimeout { get; set; }

	/// <summary>Maksymalna liczba ponownych prób w przypadku przejściowych błędów bazy danych.</summary>
	public int MaxRetryCount { get; set; }

	/// <summary>Maksymalne opóźnienie między kolejnymi próbami (strategia wycofania) wyrażone w sekundach.</summary>
	public int MaxRetryDelaySeconds { get; set; }

	/// <summary>Włącza rejestrowanie wrażliwych danych (wartości parametrów) w logach EF Core. Używać wyłącznie w środowisku deweloperskim.</summary>
	public bool EnableSensitiveDataLogging { get; set; }

	/// <summary>Włącza szczegółowe komunikaty o błędach EF Core. Używać wyłącznie w środowisku deweloperskim.</summary>
	public bool EnableDetailedErrors { get; set; }
}
