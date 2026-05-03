using AzureAISearchRagHybrid.Core.Interfaces;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories
{
	/// <summary>
	/// Bazowa klasa repozytorium dostarczająca wspólną implementację obsługi sesji bazy danych,
	/// w tym zapis zmian i zarządzanie transakcjami (manualnymi i opartymi na strategii wykonania).
	/// </summary>
	internal class BaseRepository : IDbSession
	{
		protected readonly AppDbContext _context;
		private IDbContextTransaction? _currentTransaction;
		private readonly IStringLocalizer<ErrorMessages> _errLocalizer;

		/// <summary>
		/// Inicjalizuje nową instancję <see cref="BaseRepository"/>.
		/// </summary>
		/// <param name="context">Kontekst bazy danych EF Core.</param>
		/// <param name="errLocalizer">Lokalizator komunikatów błędów.</param>
		public BaseRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		{
			_context = context;
			_errLocalizer = errLocalizer;
		}

		/// <summary>Zapisuje wszystkie oczekujące zmiany do bazy danych.</summary>
		/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
		/// <returns>Liczba zmodyfikowanych rekordów.</returns>
		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
			=> await _context.SaveChangesAsync(cancellationToken);

		/// <inheritdoc />
		public async Task ExecuteInTransactionAsync(
			Func<CancellationToken, Task> operation,
			CancellationToken cancellationToken = default)
		{
			var strategy = _context.Database.CreateExecutionStrategy();
			await strategy.ExecuteAsync(async ct =>
			{
				await using var transaction = await _context.Database.BeginTransactionAsync(ct);
				try
				{
					await operation(ct);
					await _context.SaveChangesAsync(ct);
					await transaction.CommitAsync(ct);
				}
				catch
				{
					await transaction.RollbackAsync(ct);
					throw;
				}
			}, cancellationToken);
		}

		/// <summary>
		/// Rozpóczyna nową transakcję ręczną. Rzuca wyjątek, jeśli transakcja już jest aktywna.
		/// </summary>
		/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
		public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
		{
			if (_currentTransaction is not null)
				throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Transaction_AlreadyInProgress)]);

			_currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
		}

		/// <summary>
		/// Zatwierdza aktywną transakcję i zapisuje zmiany. Rzuca wyjątek, jeśli brak aktywnej transakcji.
		/// W przypadku błędu automatycznie wycofa transakcję.
		/// </summary>
		/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
		public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
		{
			if (_currentTransaction is null)
				throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Transaction_NotInProgress)]);

			try
			{
				await _context.SaveChangesAsync(cancellationToken);
				await _currentTransaction.CommitAsync(cancellationToken);
			}
			catch
			{
				await RollbackTransactionAsync(cancellationToken);
				throw;
			}
			finally
			{
				await _currentTransaction.DisposeAsync();
				_currentTransaction = null;
			}
		}

		/// <summary>
		/// Wycofuje aktywną transakcję. Rzuca wyjątek, jeśli brak aktywnej transakcji.
		/// </summary>
		/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
		public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
		{
			if (_currentTransaction is null)
				throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Transaction_NotInProgress)]);

			try
			{
				await _currentTransaction.RollbackAsync(cancellationToken);
			}
			finally
			{
				await _currentTransaction.DisposeAsync();
				_currentTransaction = null;
			}
		}
	}
}
