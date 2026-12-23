using System.Linq.Expressions;

namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    public static class QueryExtensions
    {
        // SERVER-SIDE PAGING: Skip/Take SQL'e OFFSET/FETCH olarak çevrilir.
        // Veritabanından yalnızca istenen sayfanın kayıtları gelir.
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query, int page, int pageSize)
        {
            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            // URL'den gelen sayfa numarası sınırların dışındaysa düzelt
            page = Math.Clamp(page, 1, totalPages);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                Page = page,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }

        // DataTables'tan gelen yöne göre artan / azalan sıralama
        public static IOrderedQueryable<T> SortBy<T, TKey>(
            this IQueryable<T> query,
            Expression<Func<T, TKey>> key,
            bool descending)
        {
            return descending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);
        }
    }
}
