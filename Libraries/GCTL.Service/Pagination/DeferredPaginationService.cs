using GCTL.Core.DataTables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace GCTL.Service.Pagination
{
    public static class DeferredPaginationService
    {
        private static readonly Regex _multiSpaceRegex = new(@"\s+", RegexOptions.Compiled);
        private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> _sortPropsCache = new();
        private static readonly ConcurrentDictionary<(Type EntityType, Type KeyType, string KeyExpr), Delegate> _compiledKeyCache = new();

        private sealed class KeyHolder<T>
        {
            public List<T> Keys { get; init; } = new();
        }

        private static class ContainsMethodCache<TKey>
        {
            public static readonly MethodInfo Method = typeof(Enumerable)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == nameof(Enumerable.Contains) && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(TKey));
        }

        public static Task<PaginationResponse<TEntity>> GetPaginatedDataAsync<TEntity, TKey>(
            IQueryable<TEntity> query,
            PaginationRequest request,
            Expression<Func<TEntity, TKey>> keySelector,
            CancellationToken cancellationToken = default) where TEntity : class
        {
            return GetPaginatedDataAsync(query, request, keySelector, customSearchPredicate: null, cancellationToken);
        }

        public static async Task<PaginationResponse<TEntity>> GetPaginatedDataAsync<TEntity, TKey>(
            IQueryable<TEntity> query,
            PaginationRequest request,
            Expression<Func<TEntity, TKey>> keySelector,
            Func<string, Expression<Func<TEntity, bool>>>? customSearchPredicate,
            CancellationToken cancellationToken = default) where TEntity : class
        {
            var baseQuery = query.AsNoTracking();
            query = baseQuery;

            var requestedPage = request.PageNumber <= 0 ? 1 : request.PageNumber;
            var totalItems = await query.CountAsync(cancellationToken);
            if (totalItems == 0)
            {
                return BuildResponse(new List<TEntity>(), 0, 0, requestedPage, 10, false);
            }

            int filteredCount = totalItems;
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var normalizedTerm = _multiSpaceRegex.Replace(request.SearchTerm.Trim(), " ");
                var searchPred = customSearchPredicate != null
                    ? customSearchPredicate(normalizedTerm.ToLowerInvariant())
                    : PaginationService<TEntity>.BuildSearchPredicateForType(normalizedTerm);

                if (searchPred != null)
                {
                    query = query.Where(searchPred);
                    filteredCount = await query.CountAsync(cancellationToken);
                }
            }

            if (filteredCount == 0)
            {
                return BuildResponse(new List<TEntity>(), totalItems, 0, requestedPage, request.PageSize, request.PageSize == -1);
            }

            bool showAll = request.PageSize == -1;
            var pageSize = showAll ? filteredCount : (request.PageSize <= 0 ? 10 : request.PageSize);
            var totalPages = showAll ? 1 : (int)Math.Ceiling((double)filteredCount / pageSize);
            var pageNumber = showAll ? 1 : Math.Clamp(requestedPage, 1, Math.Max(1, totalPages));

            // Apply dynamic sorting with deterministic key fallback and tie-breaker
            query = ApplySort(query, request.SortColumn, request.SortOrder, keySelector);

            List<TEntity> orderedData;
            if (showAll)
            {
                // Show All: fetch all matching rows directly without giant IN (...) parameter lists
                orderedData = await query.ToListAsync(cancellationToken);
            }
            else
            {
                long skipLong = (long)(pageNumber - 1) * pageSize;
                int skip = skipLong > int.MaxValue ? int.MaxValue : (int)skipLong;

                // Step 1: Query ONLY the keys for the requested page (narrow index scan/seek)
                var pagedKeys = await query
                    .Select(keySelector)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                if (pagedKeys.Count == 0)
                {
                    return BuildResponse(new List<TEntity>(), totalItems, filteredCount, pageNumber, pageSize, false);
                }

                // Step 2: Fetch full rows ONLY for the matched keys using parameterized KeyHolder<TKey>
                // Use pre-search, pre-sort baseQuery since we already have the exact pagedKeys and re-order in memory.
                var param = keySelector.Parameters[0];
                var keysExpr = Expression.Property(
                    Expression.Constant(new KeyHolder<TKey> { Keys = pagedKeys }),
                    nameof(KeyHolder<TKey>.Keys));
                var containsCall = Expression.Call(ContainsMethodCache<TKey>.Method, keysExpr, keySelector.Body);
                var predicate = Expression.Lambda<Func<TEntity, bool>>(containsCall, param);

                var rawData = await baseQuery.Where(predicate).ToListAsync(cancellationToken);

                // O(N) re-ordering preserving exact SQL sort order of pagedKeys (ToLookup safely handles nulls/duplicates)
                var keyFunc = GetCompiledKeySelector(keySelector);
                var lookup = rawData.ToLookup(keyFunc);
                orderedData = new List<TEntity>(rawData.Count);
                foreach (var key in pagedKeys.Distinct())
                {
                    foreach (var item in lookup[key])
                    {
                        orderedData.Add(item);
                    }
                }
            }

            return BuildResponse(orderedData, totalItems, filteredCount, pageNumber, pageSize, showAll);
        }

        public static async Task<PaginationService<TEntity, TEntity>.PaginationResult<TEntity>> GetPaginatedResultAsync<TEntity, TKey>(
            IQueryable<TEntity> query,
            int pageNumber,
            int pageSize,
            string searchTerm,
            string sortColumn,
            string sortOrder,
            Func<string, Expression<Func<TEntity, bool>>>? customSearchPredicate,
            Expression<Func<TEntity, TKey>> keySelector,
            CancellationToken cancellationToken = default) where TEntity : class
        {
            var request = new PaginationRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortColumn = sortColumn,
                SortOrder = sortOrder
            };

            var response = await GetPaginatedDataAsync(query, request, keySelector, customSearchPredicate, cancellationToken);
            var totalPages = response.PaginationInfo?.TotalPages ?? 1;
            if (totalPages <= 0) totalPages = 1;

            return new PaginationService<TEntity, TEntity>.PaginationResult<TEntity>
            {
                Data = response.Data ?? new List<TEntity>(),
                TotalCount = response.FilteredCount,
                PaginationInfo = new PaginationService<TEntity, TEntity>.PaginationInfo
                {
                    StartItem = response.PaginationInfo?.StartItem ?? 0,
                    EndItem = response.PaginationInfo?.EndItem ?? 0,
                    TotalItems = response.FilteredCount,
                    PageNumbers = Enumerable.Range(1, totalPages).ToList(),
                    TotalPages = totalPages,
                    CurrentPage = response.PaginationInfo?.CurrentPage ?? 1
                }
            };
        }

        private static IQueryable<TEntity> ApplySort<TEntity, TKey>(
            IQueryable<TEntity> query,
            string? sortColumn,
            string? sortOrder,
            Expression<Func<TEntity, TKey>> keySelector) where TEntity : class
        {
            if (string.IsNullOrWhiteSpace(sortColumn))
            {
                // Preserve caller's OrderBy if already ordered; otherwise ensure deterministic SQL ordering
                return query is IOrderedQueryable<TEntity> ? query : query.OrderByDescending(keySelector);
            }

            var propMap = _sortPropsCache.GetOrAdd(typeof(TEntity), static t =>
                t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite &&
                                !Attribute.IsDefined(p, typeof(NotMappedAttribute)) &&
                                IsSimpleSortableType(p.PropertyType))
                    .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase));

            if (!propMap.TryGetValue(sortColumn.Trim(), out var prop))
            {
                return query is IOrderedQueryable<TEntity> ? query : query.OrderByDescending(keySelector);
            }

            bool isAsc = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase);
            var param = Expression.Parameter(typeof(TEntity), "x");
            var propAccess = Expression.Property(param, prop);
            var lambda = Expression.Lambda(propAccess, param);
            var method = isAsc ? nameof(Queryable.OrderBy) : nameof(Queryable.OrderByDescending);
            var call = Expression.Call(
                typeof(Queryable),
                method,
                new[] { typeof(TEntity), prop.PropertyType },
                query.Expression,
                Expression.Quote(lambda));

            var ordered = (IOrderedQueryable<TEntity>)query.Provider.CreateQuery<TEntity>(call);

            // Deterministic tie-breaker if sorting on a non-key column
            var keyBody = keySelector.Body is UnaryExpression unary ? unary.Operand : keySelector.Body;
            var keyMemberName = (keyBody as MemberExpression)?.Member.Name;
            if (!string.Equals(prop.Name, keyMemberName, StringComparison.OrdinalIgnoreCase))
            {
                ordered = isAsc
                    ? ordered.ThenBy(keySelector)
                    : ordered.ThenByDescending(keySelector);
            }

            return ordered;
        }

        private static bool IsSimpleSortableType(Type type)
        {
            var underlying = Nullable.GetUnderlyingType(type) ?? type;
            return underlying.IsPrimitive ||
                   underlying == typeof(string) ||
                   underlying == typeof(DateTime) ||
                   underlying == typeof(DateTimeOffset) ||
                   underlying == typeof(decimal) ||
                   underlying == typeof(Guid);
        }

        private static Func<TEntity, TKey> GetCompiledKeySelector<TEntity, TKey>(Expression<Func<TEntity, TKey>> keySelector)
        {
            var cacheKey = (typeof(TEntity), typeof(TKey), keySelector.ToString());
            return (Func<TEntity, TKey>)_compiledKeyCache.GetOrAdd(cacheKey, _ => keySelector.Compile());
        }

        private static PaginationResponse<TEntity> BuildResponse<TEntity>(
            List<TEntity> data,
            int totalItems,
            int filteredCount,
            int pageNumber,
            int pageSize,
            bool showAll)
        {
            int effectivePageSize = showAll ? Math.Max(1, filteredCount) : (pageSize <= 0 ? 10 : pageSize);
            int totalPages = filteredCount == 0 ? 0 : (showAll ? 1 : (int)Math.Ceiling((double)filteredCount / effectivePageSize));
            int startItem = data.Count == 0 ? 0 : (pageNumber - 1) * effectivePageSize + 1;
            int endItem = data.Count == 0 ? 0 : Math.Min(pageNumber * effectivePageSize, filteredCount);

            return new PaginationResponse<TEntity>
            {
                Data = data,
                TotalCount = totalItems,
                FilteredCount = filteredCount,
                PaginationInfo = new PaginationResponse<TEntity>.PaginationInfo2
                {
                    StartItem = startItem,
                    EndItem = endItem,
                    TotalItems = filteredCount,
                    TotalPages = totalPages,
                    CurrentPage = pageNumber
                }
            };
        }
    }
}
