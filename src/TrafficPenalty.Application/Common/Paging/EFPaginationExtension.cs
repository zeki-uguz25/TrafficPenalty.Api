using Microsoft.EntityFrameworkCore;

namespace TrafficPenalty.Application.Common.Paging;

public static class EFPaginationExtension
{
    public static IQueryable<T> ToPage<T>(
        this IQueryable<T> query,
        PageRequest pageRequest)
    {
        var safePageIndex = Math.Max(1, pageRequest.PageIndex);
        var safePageSize = Math.Max(1, pageRequest.PageSize);

        return query
            .Skip((safePageIndex - 1) * safePageSize)
            .Take(safePageSize);
    }

    public static async Task<PageResult<T>> ToPageResultAsync<T>(
        this IQueryable<T> query,
        PageRequest page,
        CancellationToken cancellationToken = default)
    {
        var safePageIndex = Math.Max(1, page.PageIndex);
        var safePageSize = Math.Max(1, page.PageSize);
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((safePageIndex - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return new PageResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            CurrentPage = safePageIndex,
            PageSize = safePageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)safePageSize)
        };
    }
}
