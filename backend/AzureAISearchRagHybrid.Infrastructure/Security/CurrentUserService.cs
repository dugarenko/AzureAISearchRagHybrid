namespace AzureAISearchRagHybrid.Infrastructure.Security;

using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

/// <summary>
/// Serwis dostarczający informacje o aktualnie zalogowanym użytkowniku
/// na podstawie claims z tokenu JWT w bieżącym kontekstu HTTP.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	/// <summary>
	/// Inicjalizuje serwis bieżącego użytkownika.
	/// </summary>
	/// <param name="httpContextAccessor">Akcesor kontekstu HTTP.</param>
	public CurrentUserService(IHttpContextAccessor httpContextAccessor)
	{
		_httpContextAccessor = httpContextAccessor;
	}

	private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

	/// <summary>Identyfikator zalogowanego użytkownika lub <c>null</c> gdy użytkownik nie jest uwierzytelniony.</summary>
	public int? UserId
	{
		get
		{
			var value = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			return int.TryParse(value, out var id) ? id : null;
		}
	}

	/// <summary>Adres e-mail zalogowanego użytkownika lub <c>null</c>.</summary>
	public string? Email => User?.FindFirst(ClaimTypes.Email)?.Value;

	/// <summary>Nazwa wyświetlana zalogowanego użytkownika lub <c>null</c>.</summary>
	public string? DisplayName => User?.FindFirst(ClaimTypes.Name)?.Value;

	/// <summary>Określa, czy użytkownik jest uwierzytelniony.</summary>
	public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

	/// <summary>Sprawdza, czy zalogowany użytkownik posiada podaną rolę.</summary>
	public bool IsInRole(string role) => User?.IsInRole(role) ?? false;

	/// <summary>Lista ról przypisanych do zalogowanego użytkownika.</summary>
	public IReadOnlyList<string> Roles =>
		User?.Claims
			.Where(c => c.Type == ClaimTypes.Role)
			.Select(c => c.Value)
			.ToList()
			.AsReadOnly()
		?? (IReadOnlyList<string>)[];

	/// <summary>Adres IP klienta wysyłającego żądanie lub <c>null</c>.</summary>
	public string? IpAddress =>
		_httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
