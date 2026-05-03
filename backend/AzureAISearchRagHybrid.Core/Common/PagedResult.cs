using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;

namespace AzureAISearchRagHybrid.Core.Common;

/// <summary>
/// Reprezentuje stroną wyników z informacjami o paginacji.
/// </summary>
/// <typeparam name="T">Typ elementów na stronie.</typeparam>
public sealed class PagedResult<T>
{
	private static readonly Microsoft.Extensions.Localization.IStringLocalizer<ErrorMessages> _localizer
		= StaticLocalizer.For<ErrorMessages>();

	public IReadOnlyList<T> Items { get; }
	public int TotalCount { get; }
	public int Page { get; }
	public int PageSize { get; }
	public int TotalPages { get; }
	public bool HasPreviousPage => Page > 1;
	public bool HasNextPage => Page < TotalPages;

	public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
	{
		if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), _localizer[nameof(ErrorMessages.PagedResult_PageMustBePositive)].Value);
		if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), _localizer[nameof(ErrorMessages.PagedResult_PageSizeMustBePositive)].Value);

		Items = items ?? throw new ArgumentNullException(nameof(items));
		TotalCount = totalCount;
		Page = page;
		PageSize = pageSize;
		TotalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / pageSize);
	}

	/// <summary>
	/// Tworzy pusty wynik paginacji.
	/// </summary>
	public static PagedResult<T> Empty(int page = 1, int pageSize = 10) =>
		new(Array.Empty<T>(), 0, page, pageSize);

	/// <summary>
	/// Rzutuje elementy na nowy typ.
	/// </summary>
	public PagedResult<TOut> Map<TOut>(Func<T, TOut> mapper)
	{
		var projectedItems = Items.Select(mapper).ToList();
		return new PagedResult<TOut>(projectedItems, TotalCount, Page, PageSize);
	}

	/// <summary>
	/// Opakowuje wynik paginacji w pomyślny <see cref="Result{T}"/>.
	/// </summary>
	public Result<PagedResult<T>> ToResult() => Result.Success(this);
}
