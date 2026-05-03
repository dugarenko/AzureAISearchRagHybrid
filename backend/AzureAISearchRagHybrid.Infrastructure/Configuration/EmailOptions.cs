using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Infrastructure.Configuration;

/// <summary>
/// Opcje konfiguracyjne serwisu poczty elektronicznej (SMTP).
/// Sekcja konfiguracyjna: <c>Email</c>.
/// </summary>
public class EmailOptions
{
	/// <summary>Nazwa sekcji konfiguracyjnej w pliku appsettings.json.</summary>
	public const string SectionName = "Email";

	/// <summary>Adres hosta serwera SMTP (np. <c>smtp.sendgrid.net</c>).</summary>
	[Required]
	public string SmtpHost { get; set; } = string.Empty;

	/// <summary>Numer portu serwera SMTP (np. 587 dla STARTTLS, 465 dla SSL).</summary>
	public int SmtpPort { get; set; }

	/// <summary>Określa, czy połączenie SMTP ma być szyfrowane protokołem SSL/TLS.</summary>
	public bool EnableSsl { get; set; }

	/// <summary>Opcjonalna nazwa użytkownika do uwierzytelnienia na serwerze SMTP.</summary>
	public string? SmtpUser { get; set; }

	/// <summary>Opcjonalne hasło do uwierzytelnienia na serwerze SMTP.</summary>
	public string? SmtpPassword { get; set; }

	/// <summary>Adres e-mail nadawcy wiadomości (pole <c>From</c>).</summary>
	[Required]
	public string FromAddress { get; set; } = string.Empty;

	/// <summary>Wyświetlana nazwa nadawcy wiadomości (pole <c>From</c>).</summary>
	public string FromName { get; set; } = string.Empty;

	/// <summary>Bazowy adres URL aplikacji używany do generowania linków w wiadomościach e-mail.</summary>
	[Required]
	public string AppBaseUrl { get; set; } = string.Empty;

	/// <summary>Czas ważności tokenu aktywacyjnego konta wyrażony w godzinach.</summary>
	public int ActivationTokenExpiryHours { get; set; }
}
