namespace Shared.Infrastructure.Persistence.Query;

using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Helper methods for common query patterns on SQLite.
/// Provides easy-to-use methods for searching, filtering, and paginating data.
/// </summary>
public static class QueryHelpers
{
    /// <summary>
    /// Searches for entities by text in multiple properties.
    /// Example: SearchByText(dbSet, "John", x => x.Name, x => x.Email)
    /// </summary>
    public static QueryBuilder<T> SearchByText<T>(
        this IQueryable<T> query,
        string searchTerm,
        params Expression<Func<T, string>>[] properties) where T : class
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new QueryBuilder<T>(query);

        var builder = new QueryBuilder<T>(query);
        var searchLower = searchTerm.ToLower();

        // Create a filter that checks if any property contains the search term
        var parameter = Expression.Parameter(typeof(T));
        Expression? orExpression = null;

        foreach (var property in properties)
        {
            var memberAccess = (MemberExpression)property.Body;
            var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

            // Create: property.ToLower().Contains(searchTerm)
            var toLowerMethod = typeof(string).GetMethod("ToLower", System.Type.EmptyTypes);
            var toLower = Expression.Call(propertyAccess, toLowerMethod!);

            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var constant = Expression.Constant(searchLower);
            var contains = Expression.Call(toLower, containsMethod!, constant);

            orExpression = orExpression == null
                ? contains
                : Expression.Or(orExpression, contains);
        }

        if (orExpression != null)
        {
            var lambda = Expression.Lambda<Func<T, bool>>(orExpression, parameter);
            builder = builder.Where(lambda);
        }

        return builder;
    }

    /// <summary>
    /// Filters entities by exact status/enum value.
    /// </summary>
    public static QueryBuilder<T> FilterByStatus<T, TEnum>(
        this IQueryable<T> query,
        Expression<Func<T, TEnum>> statusProperty,
        TEnum value) where T : class where TEnum : Enum
    {
        var builder = new QueryBuilder<T>(query);
        return builder.WhereEquals(statusProperty, value);
    }

    /// <summary>
    /// Filters entities by date range (between startDate and endDate).
    /// </summary>
    public static QueryBuilder<T> FilterByDateRange<T>(
        this IQueryable<T> query,
        Expression<Func<T, DateTime>> dateProperty,
        DateTime startDate,
        DateTime endDate) where T : class
    {
        var builder = new QueryBuilder<T>(query);
        return builder.WhereBetween(dateProperty, startDate, endDate);
    }

    /// <summary>
    /// Filters entities by date range (nullable DateTime).
    /// </summary>
    public static QueryBuilder<T> FilterByDateRange<T>(
        this IQueryable<T> query,
        Expression<Func<T, DateTime?>> dateProperty,
        DateTime startDate,
        DateTime endDate) where T : class
    {
        var builder = new QueryBuilder<T>(query);
        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)dateProperty.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

        var minConstant = Expression.Constant(startDate);
        var maxConstant = Expression.Constant(endDate);

        var greaterOrEqual = Expression.GreaterThanOrEqual(propertyAccess, minConstant);
        var lessOrEqual = Expression.LessThanOrEqual(propertyAccess, maxConstant);
        var between = Expression.And(greaterOrEqual, lessOrEqual);

        var lambda = Expression.Lambda<Func<T, bool>>(between, parameter);
        return builder.Where(lambda);
    }

    /// <summary>
    /// Gets entities created within the last N days.
    /// </summary>
    public static QueryBuilder<T> FilterByRecentCreation<T>(
        this IQueryable<T> query,
        Expression<Func<T, DateTime>> createdAtProperty,
        int daysBack) where T : class
    {
        var startDate = DateTime.UtcNow.AddDays(-daysBack);
        return query.FilterByDateRange(createdAtProperty, startDate, DateTime.UtcNow);
    }

    /// <summary>
    /// Filters by user ID or tenant ID with common property name.
    /// </summary>
    public static QueryBuilder<T> FilterByUser<T>(
        this IQueryable<T> query,
        Expression<Func<T, Guid>> userProperty,
        Guid userId) where T : class
    {
        return new QueryBuilder<T>(query).WhereEquals(userProperty, userId);
    }

    /// <summary>
    /// Filters soft-deleted entities (IsDeleted = false).
    /// </summary>
    public static QueryBuilder<T> FilterActive<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> isDeletedProperty) where T : class
    {
        return new QueryBuilder<T>(query).WhereEquals(isDeletedProperty, false);
    }

    /// <summary>
    /// Gets only deleted entities (IsDeleted = true).
    /// </summary>
    public static QueryBuilder<T> FilterDeleted<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> isDeletedProperty) where T : class
    {
        return new QueryBuilder<T>(query).WhereEquals(isDeletedProperty, true);
    }

    /// <summary>
    /// Applies simple pagination with default page size of 10.
    /// </summary>
    public static QueryBuilder<T> PaginateDefault<T>(
        this IQueryable<T> query,
        int pageNumber) where T : class
    {
        return new QueryBuilder<T>(query).Paginate(pageNumber, 10);
    }

    /// <summary>
    /// Gets top N results.
    /// </summary>
    public static QueryBuilder<T> Top<T>(
        this IQueryable<T> query,
        int count) where T : class
    {
        return new QueryBuilder<T>(query).Take(count);
    }

    /// <summary>
    /// Gets random N results (useful for suggestions).
    /// </summary>
    public static async Task<List<T>> GetRandomAsync<T>(
        this IQueryable<T> query,
        int count,
        CancellationToken cancellationToken = default) where T : class
    {
        return await query
            .OrderBy(x => Guid.NewGuid())
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}

/// <summary>
/// Advanced query helpers for complex filtering scenarios.
/// </summary>
public static class AdvancedQueryHelpers
{
    /// <summary>
    /// Filters by multiple enum values (OR condition).
    /// Example: FilterByMultipleStatus(dbSet, x => x.Status, NoteStatus.Active, NoteStatus.Draft)
    /// </summary>
    public static QueryBuilder<T> FilterByMultipleStatus<T, TEnum>(
        this IQueryable<T> query,
        Expression<Func<T, TEnum>> statusProperty,
        params TEnum[] values) where T : class where TEnum : Enum
    {
        return new QueryBuilder<T>(query).WhereIn(statusProperty, values);
    }

    /// <summary>
    /// Filters by priority with common threshold comparison.
    /// Example: FilterByPriorityAbove(dbSet, x => x.Priority, 2) for Priority >= 2
    /// </summary>
    public static QueryBuilder<T> FilterByThreshold<T, TValue>(
        this IQueryable<T> query,
        Expression<Func<T, TValue>> property,
        TValue threshold) where T : class where TValue : IComparable<TValue>
    {
        return new QueryBuilder<T>(query).WhereGreaterThan(property, threshold);
    }

    /// <summary>
    /// Filters by priority below threshold (Priority < threshold).
    /// </summary>
    public static QueryBuilder<T> FilterByThresholdBelow<T, TValue>(
        this IQueryable<T> query,
        Expression<Func<T, TValue>> property,
        TValue threshold) where T : class where TValue : IComparable<TValue>
    {
        return new QueryBuilder<T>(query).WhereLessThan(property, threshold);
    }

    /// <summary>
    /// Filters by both user and status (common combination).
    /// </summary>
    public static QueryBuilder<T> FilterByUserAndStatus<T, TEnum>(
        this IQueryable<T> query,
        Expression<Func<T, Guid>> userProperty,
        Guid userId,
        Expression<Func<T, TEnum>> statusProperty,
        TEnum status) where T : class where TEnum : Enum
    {
        return new QueryBuilder<T>(query)
            .WhereEquals(userProperty, userId)
            .WhereEquals(statusProperty, status);
    }

    /// <summary>
    /// Filters by user, status, and active state (most common combination for Notes).
    /// </summary>
    public static QueryBuilder<T> FilterByUserStatusActive<T, TEnum>(
        this IQueryable<T> query,
        Expression<Func<T, Guid>> userProperty,
        Guid userId,
        Expression<Func<T, TEnum>> statusProperty,
        TEnum status,
        Expression<Func<T, bool>> isDeletedProperty) where T : class where TEnum : Enum
    {
        return new QueryBuilder<T>(query)
            .WhereEquals(userProperty, userId)
            .WhereEquals(statusProperty, status)
            .WhereEquals(isDeletedProperty, false);
    }

    /// <summary>
    /// Full-text search with fuzzy matching on multiple properties.
    /// </summary>
    public static QueryBuilder<T> FuzzySearch<T>(
        this IQueryable<T> query,
        string searchTerm,
        params Expression<Func<T, string>>[] properties) where T : class
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new QueryBuilder<T>(query);

        return query.SearchByText(searchTerm, properties);
    }

    /// <summary>
    /// Filters by collection contains (useful for tags, categories).
    /// Example: FilterByTag(dbSet, x => x.Tags, "important")
    /// </summary>
    public static QueryBuilder<T> FilterByCollectionContains<T>(
        this IQueryable<T> query,
        Expression<Func<T, IEnumerable<string>>> collectionProperty,
        string value) where T : class
    {
        if (string.IsNullOrEmpty(value))
            return new QueryBuilder<T>(query);

        var builder = new QueryBuilder<T>(query);
        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)collectionProperty.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

        var containsMethod = typeof(Enumerable).GetMethods()
            .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(string));

        var constant = Expression.Constant(value);
        var contains = Expression.Call(containsMethod, propertyAccess, constant);

        var lambda = Expression.Lambda<Func<T, bool>>(contains, parameter);
        return builder.Where(lambda);
    }

    /// <summary>
    /// Gets statistics about query results (count, without executing full query).
    /// </summary>
    public static async Task<QueryStats> GetStatsAsync<T>(
        this IQueryable<T> query,
        CancellationToken cancellationToken = default) where T : class
    {
        var total = await query.CountAsync(cancellationToken);
        var hasAny = total > 0;

        return new QueryStats
        {
            TotalCount = total,
            HasResults = hasAny
        };
    }
}

/// <summary>
/// Statistics about query results.
/// </summary>
public class QueryStats
{
    /// <summary>
    /// Total number of matching records.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Whether any records match the query.
    /// </summary>
    public bool HasResults { get; set; }

    /// <summary>
    /// Whether the query returned no results.
    /// </summary>
    public bool IsEmpty => !HasResults;
}
