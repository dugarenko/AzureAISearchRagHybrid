namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Wysyła transakcyjne wiadomości e-mail w imieniu aplikacji.
/// </summary>
public interface IEmailService
{
	/// <summary>
	/// Wysyła wiadomość e-mail z aktywacją konta zawierającą link z tokenem aktywacyjnym.
	/// </summary>
	Task SendActivationEmailAsync(
		string toEmail,
		string fullName,
		string activationToken,
		CancellationToken cancellationToken = default);
}
