namespace AzureAISearchRagHybrid.Core.Interfaces;

/// <summary>
/// Cienka abstrakcja nad DbContext do zapisywania zmian i zarządzania transakcjami.
/// </summary>
public interface IDbSession
{
	/// <summary>Zapisuje wszystkie śledzone zmiany w bazie danych.</summary>
	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Wykonuje <paramref name="operation"/> wewnątrz transakcji bazodanowej zgodnej
	/// z <c>SqlServerRetryingExecutionStrategy</c>.
	/// Operacja powinna jedynie mutować śledzone encje; SaveChanges i Commit
	/// są wywoływane automatycznie przez tę metodę.
	/// </summary>
	Task ExecuteInTransactionAsync(
		Func<CancellationToken, Task> operation,
		CancellationToken cancellationToken = default);

	/// <summary>Rozpoczyna nową transakcję bazodanową.
	/// UWAGA: niekompatybilne z SqlServerRetryingExecutionStrategy — zamiast tego użyj
	/// <see cref="ExecuteInTransactionAsync"/>.</summary>
	Task BeginTransactionAsync(CancellationToken cancellationToken = default);

	/// <summary>Zatwierdza bieżącą transakcję bazodanową.</summary>
	Task CommitTransactionAsync(CancellationToken cancellationToken = default);

	/// <summary>Wycofuje bieżącą transakcję bazodanową.</summary>
	Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
