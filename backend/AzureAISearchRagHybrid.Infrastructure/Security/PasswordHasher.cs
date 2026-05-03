using AzureAISearchRagHybrid.Core.Interfaces.Services;

namespace AzureAISearchRagHybrid.Infrastructure.Security;

/// <summary>
/// Implementacja serwisu haszowania haseł oparta o algorytm BCrypt.
/// Używa współczynnika pracy (work factor) równego 12.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
	/// <summary>Generuje has BCrypt dla podanego hasła jawnego.</summary>
	/// <param name="password">Hasło jawne do zahaszowania.</param>
	/// <returns>Has BCrypt zawierający sól i skrót.</returns>
	public string Hash(string password)
		=> BCrypt.Net.BCrypt.HashPassword(password, 12);

	/// <summary>Weryfikuje zgodność hasła jawnego z przechowywanym hashem BCrypt.</summary>
	/// <param name="password">Hasło jawne do weryfikacji.</param>
	/// <param name="hash">Przechowywany has BCrypt.</param>
	/// <returns><c>true</c> jeśli hasło jest poprawne; w przeciwnym razie <c>false</c>.</returns>
	public bool Verify(string password, string hash)
		=> BCrypt.Net.BCrypt.Verify(password, hash);
}
