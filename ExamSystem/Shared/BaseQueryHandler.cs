using System.Linq.Expressions;

namespace ExamSystem.Shared
{
    public abstract class BaseQueryHandler
    {
        protected void ValidatePagination(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                throw new ValidationException("PageNumber must be at least 1.");

            if (pageSize < 1)
                throw new ValidationException("PageSize must be at least 1.");
        }

        protected IQueryable<T> ApplySearch<T>(IQueryable<T> query, string? search, Func<T, string> selector)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x => selector(x).ToLower().Contains(term));
            }
            return query;
        }

        protected IQueryable<T> ApplySorting<T, TKey>(
      IQueryable<T> query,
      string sortBy,
      string sortDir,
      Expression<Func<T, TKey>> keySelectorDefault,
      Dictionary<string, Expression<Func<T, TKey>>>? customSelectors = null)
        {
            bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);

            if (customSelectors != null && customSelectors.ContainsKey(sortBy.ToLower()))
            {
                var selector = customSelectors[sortBy.ToLower()];
                return asc ? query.OrderBy(selector) : query.OrderByDescending(selector);
            }

            return asc ? query.OrderBy(keySelectorDefault) : query.OrderByDescending(keySelectorDefault);
        }

        protected IQueryable<T> ApplyPagination<T>(IQueryable<T> query, int pageNumber, int pageSize)
        {
            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }
    }
}
