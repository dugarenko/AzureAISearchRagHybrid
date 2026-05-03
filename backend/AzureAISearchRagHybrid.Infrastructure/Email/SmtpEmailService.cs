using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Infrastructure.Configuration;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace AzureAISearchRagHybrid.Infrastructure.Email;

/// <summary>
/// Implementacja serwisu poczty elektronicznej wysyłająca wiadomości przez protokół SMTP.
/// Obsługuje wysyłanie e-maili aktywacyjnych konta użytkownika.
/// </summary>
public sealed class SmtpEmailService : IEmailService
{
	private readonly EmailOptions _options;
	private readonly ILogger<SmtpEmailService> _logger;
	private readonly IEmailTemplateProvider _emailTemplates;
	private readonly IStringLocalizer<ApiMessages> _apiLocalizer;
	private readonly ILogLocalizationService _logLocalization;

	/// <summary>
	/// Inicjalizuje serwis email SMTP.
	/// </summary>
	public SmtpEmailService(
		IOptions<EmailOptions> options,
		ILogger<SmtpEmailService> logger,
		IEmailTemplateProvider emailTemplates,
		IStringLocalizer<ApiMessages> apiLocalizer,
		ILogLocalizationService logLocalization)
	{
		_options = options.Value;
		_logger = logger;
		_emailTemplates = emailTemplates;
		_apiLocalizer = apiLocalizer;
		_logLocalization = logLocalization;
	}

	/// <summary>
	/// Wysyła wiadomość e-mail z linkiem aktywacyjnym konta użytkownika.
	/// </summary>
	/// <param name="toEmail">Adres e-mail odbiorcy.</param>
	/// <param name="fullName">Pełna nazwa odbiorcy wyświetlana w treści wiadomości.</param>
	/// <param name="activationToken">Token aktywacyjny dołączany do linku aktywacyjnego.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	public async Task SendActivationEmailAsync(
		string toEmail,
		string fullName,
		string activationToken,
		CancellationToken cancellationToken = default)
	{
		var activationUrl = $"{_options.AppBaseUrl}/activate?token={activationToken}";

		var subject = _apiLocalizer[nameof(ApiMessages.Email_ActivationSubject)];
		var body = await _emailTemplates.GetActivationEmailBodyAsync(
			fullName, activationUrl, _options.ActivationTokenExpiryHours, cancellationToken);

		await SendAsync(toEmail, fullName, subject, body, cancellationToken);
	}

	/// <summary>Wysyła wiadomość e-mail o podanej treści HTML do wskazanego odbiorcy.</summary>
	private async Task SendAsync(
		string toEmail,
		string toName,
		string subject,
		string htmlBody,
		CancellationToken cancellationToken)
	{
		using var client = CreateSmtpClient();
		using var message = new MailMessage
		{
			From = new MailAddress(_options.FromAddress, _options.FromName),
			Subject = subject,
			Body = htmlBody,
			IsBodyHtml = true
		};
		message.To.Add(new MailAddress(toEmail, toName)); ;

		_logger.LogInformation((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Email_Sending)], toEmail, subject);

		await client.SendMailAsync(message, cancellationToken);

		_logger.LogInformation((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Email_Sent)], toEmail);
	}

	/// <summary>Tworzy skonfigurowanego klienta SMTP na podstawie opcji z konfiguracji aplikacji.</summary>
	private SmtpClient CreateSmtpClient()
	{
		var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
		{
			EnableSsl = _options.EnableSsl,
			DeliveryMethod = SmtpDeliveryMethod.Network
		};

		if (!string.IsNullOrEmpty(_options.SmtpUser))
			client.Credentials = new NetworkCredential(_options.SmtpUser, _options.SmtpPassword);
		else
			client.UseDefaultCredentials = true;

		return client;
	}
}
