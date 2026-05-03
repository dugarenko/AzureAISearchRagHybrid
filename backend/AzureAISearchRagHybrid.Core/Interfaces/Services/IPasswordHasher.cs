namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Dostarcza funkcji haszowania haseł i ich weryfikacji.
/// </summary>
public interface IPasswordHasher
{
	/// <summary>
	/// Tworzy skrót BCrypt/PBKDF2 hasła podanego w postaci jawnej.
	/// </summary>
	string Hash(string password);

	/// <summary>
	/// Weryfikuje hasło jawne względem przechowywanego skrótu.
	/// </summary>
	bool Verify(string password, string hash);
}
