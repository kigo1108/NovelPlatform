namespace VinaHis.Infrastructure.Repositories;

internal static class QueryableExtensions
{
    internal static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, int page, int pageSize)
        => page == 0 && pageSize == 0 ? query : query.Skip((page - 1) * pageSize).Take(pageSize);
}
