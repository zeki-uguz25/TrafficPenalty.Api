namespace TrafficPenalty.Application.Common.Paging;

/// <summary>
/// PageResult&lt;T&gt;'nin generic olmayan yüzü; sayfalama bilgisini (Razor partial view gibi)
/// tipten bağımsız tüketen yerlerde kullanılır.
/// </summary>
public interface IPageResultViewModel
{
    int TotalCount { get; }
    int CurrentPage { get; }
    int PageSize { get; }
    int TotalPages { get; }
    bool HasNextPage { get; }
    bool HasPreviousPage { get; }
    bool IsFirstPage { get; }
    bool IsLastPage { get; }
}

public class PageResult<T> : IPageResultViewModel
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }

    public bool HasNextPage => CurrentPage < TotalPages;
    public bool HasPreviousPage => CurrentPage > 1;

    public bool IsFirstPage => CurrentPage == 1;
    public bool IsLastPage => CurrentPage >= TotalPages;
}
