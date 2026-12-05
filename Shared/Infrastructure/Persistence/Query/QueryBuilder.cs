namespace Shared.Infrastructure.Persistence.Query;

using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Fluent query builder for SQLite with LINQ-like syntax.
/// Provides readable, chainable methods for filtering, sorting, and selecting data.
/// Example: dbSet.Query()
///     .WhereEquals(x => x.Name, "John")
///     .WhereGreaterThan(x => x.Age, 18)
///     .OrderByDescending(x => x.CreatedAt)
///     .Paginate(1, 10)
///     .ToListAsync();
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public class QueryBuilder<T> where T : class
{
    private readonly IQueryable<T> _query;
    private Expression<Func<T, bool>>? _filter;
    private Func<IQueryable<T>, IOrderedQueryable<T>>? _orderBy;
    private int? _skip;
    private int? _take;

    public QueryBuilder(IQueryable<T> query)
    {
        _query = query ?? throw new ArgumentNullException(nameof(query));
    }

    /// <summary>
    /// Adds a WHERE filter to the query.
    /// </summary>
    public QueryBuilder<T> Where(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        if (_filter == null)
        {
            _filter = predicate;
        }
        else
        {
            // Combine filters with AND
            var parameter = Expression.Parameter(typeof(T));
            var invokedFilter = Expression.Invoke(_filter, parameter);
            var invokedPredicate = Expression.Invoke(predicate, parameter);
            var combined = Expression.And(invokedFilter, invokedPredicate);
            _filter = Expression.Lambda<Func<T, bool>>(combined, parameter);
        }

        return this;
    }

    /// <summary>
    /// Filters by exact property equality (WHERE property = value).
    /// </summary>
    public QueryBuilder<T> WhereEquals<TValue>(Expression<Func<T, TValue>> property, TValue value)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var constant = Expression.Constant(value);
        var equality = Expression.Equal(propertyAccess, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by string contains (WHERE property LIKE '%value%').
    /// </summary>
    public QueryBuilder<T> WhereContains(Expression<Func<T, string>> property, string value)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));
        if (string.IsNullOrEmpty(value)) return this;

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
        var constant = Expression.Constant(value);
        var contains = Expression.Call(propertyAccess, containsMethod!, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(contains, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by string starts with (WHERE property LIKE 'value%').
    /// </summary>
    public QueryBuilder<T> WhereStartsWith(Expression<Func<T, string>> property, string value)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));
        if (string.IsNullOrEmpty(value)) return this;

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
        var constant = Expression.Constant(value);
        var startsWith = Expression.Call(propertyAccess, startsWithMethod!, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(startsWith, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by string ends with (WHERE property LIKE '%value').
    /// </summary>
    public QueryBuilder<T> WhereEndsWith(Expression<Func<T, string>> property, string value)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));
        if (string.IsNullOrEmpty(value)) return this;

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var endsWithMethod = typeof(string).GetMethod("EndsWith", new[] { typeof(string) });
        var constant = Expression.Constant(value);
        var endsWith = Expression.Call(propertyAccess, endsWithMethod!, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(endsWith, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by range (WHERE property >= min AND property <= max).
    /// </summary>
    public QueryBuilder<T> WhereBetween<TValue>(Expression<Func<T, TValue>> property, TValue min, TValue max)
        where TValue : IComparable<TValue>
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

        var minConstant = Expression.Constant(min);
        var maxConstant = Expression.Constant(max);

        var greaterOrEqual = Expression.GreaterThanOrEqual(propertyAccess, minConstant);
        var lessOrEqual = Expression.LessThanOrEqual(propertyAccess, maxConstant);
        var between = Expression.And(greaterOrEqual, lessOrEqual);

        var lambda = Expression.Lambda<Func<T, bool>>(between, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by comparison operator (WHERE property > value).
    /// </summary>
    public QueryBuilder<T> WhereGreaterThan<TValue>(Expression<Func<T, TValue>> property, TValue value)
        where TValue : IComparable<TValue>
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var constant = Expression.Constant(value);
        var greaterThan = Expression.GreaterThan(propertyAccess, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(greaterThan, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by less than comparison (WHERE property < value).
    /// </summary>
    public QueryBuilder<T> WhereLessThan<TValue>(Expression<Func<T, TValue>> property, TValue value)
        where TValue : IComparable<TValue>
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var constant = Expression.Constant(value);
        var lessThan = Expression.LessThan(propertyAccess, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(lessThan, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by IN clause (WHERE property IN (values)).
    /// </summary>
    public QueryBuilder<T> WhereIn<TValue>(Expression<Func<T, TValue>> property, IEnumerable<TValue> values)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));
        if (values == null) throw new ArgumentNullException(nameof(values));

        var valuesList = values.ToList();
        if (!valuesList.Any()) return this;

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

        // Build: propertyAccess == val1 || propertyAccess == val2 || ...
        Expression? orExpression = null;
        foreach (var value in valuesList)
        {
            var constant = Expression.Constant(value);
            var equality = Expression.Equal(propertyAccess, constant);

            orExpression = orExpression == null
                ? equality
                : Expression.Or(orExpression, equality);
        }

        if (orExpression == null) return this;

        var lambda = Expression.Lambda<Func<T, bool>>(orExpression, parameter);
        return Where(lambda);
    }

    /// <summary>
    /// Filters by NOT IN clause (WHERE property NOT IN (values)).
    /// </summary>
    public QueryBuilder<T> WhereNotIn<TValue>(Expression<Func<T, TValue>> property, IEnumerable<TValue> values)
    {
        if (property == null) throw new ArgumentNullException(nameof(property));
        if (values == null) throw new ArgumentNullException(nameof(values));

        var valuesList = values.ToList();
        if (!valuesList.Any()) return this;

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);

        // Build: propertyAccess != val1 && propertyAccess != val2 && ...
        Expression? andExpression = null;
        foreach (var value in valuesList)
        {
            var constant = Expression.Constant(value);
            var inequality = Expression.NotEqual(propertyAccess, constant);

            andExpression = andExpression == null
                ? inequality
                : Expression.And(andExpression, inequality);
        }

        if (andExpression == null) return this;

        var lambda = Expression.Lambda<Func<T, bool>>(andExpression, parameter);
        return Where(lambda);
    }

    /// <summary>
    /// Filters by null check (WHERE property IS NULL).
    /// </summary>
    public QueryBuilder<T> WhereIsNull<TValue>(Expression<Func<T, TValue?>> property) where TValue : class
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var isNull = Expression.Equal(propertyAccess, Expression.Constant(null));
        var lambda = Expression.Lambda<Func<T, bool>>(isNull, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Filters by not null check (WHERE property IS NOT NULL).
    /// </summary>
    public QueryBuilder<T> WhereIsNotNull<TValue>(Expression<Func<T, TValue?>> property) where TValue : class
    {
        if (property == null) throw new ArgumentNullException(nameof(property));

        var parameter = Expression.Parameter(typeof(T));
        var memberAccess = (MemberExpression)property.Body;
        var propertyAccess = Expression.Property(parameter, ((PropertyInfo)memberAccess.Member).Name);
        var isNotNull = Expression.NotEqual(propertyAccess, Expression.Constant(null));
        var lambda = Expression.Lambda<Func<T, bool>>(isNotNull, parameter);

        return Where(lambda);
    }

    /// <summary>
    /// Orders by ascending.
    /// </summary>
    public QueryBuilder<T> OrderByAscending<TKey>(Expression<Func<T, TKey>> keySelector)
    {
        if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));

        _orderBy = q => q.OrderBy(keySelector);
        return this;
    }

    /// <summary>
    /// Orders by descending.
    /// </summary>
    public QueryBuilder<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> keySelector)
    {
        if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));

        _orderBy = q => q.OrderByDescending(keySelector);
        return this;
    }

    /// <summary>
    /// Orders by multiple fields (secondary sort).
    /// </summary>
    public QueryBuilder<T> ThenByAscending<TKey>(Expression<Func<T, TKey>> keySelector)
    {
        if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));

        if (_orderBy == null)
            return OrderByAscending(keySelector);

        var previousOrderBy = _orderBy;
        _orderBy = q => previousOrderBy(q).ThenBy(keySelector);
        return this;
    }

    /// <summary>
    /// Orders by multiple fields (secondary sort, descending).
    /// </summary>
    public QueryBuilder<T> ThenByDescending<TKey>(Expression<Func<T, TKey>> keySelector)
    {
        if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));

        if (_orderBy == null)
            return OrderByDescending(keySelector);

        var previousOrderBy = _orderBy;
        _orderBy = q => previousOrderBy(q).ThenByDescending(keySelector);
        return this;
    }

    /// <summary>
    /// Skips a number of records (pagination).
    /// </summary>
    public QueryBuilder<T> Skip(int count)
    {
        if (count < 0) throw new ArgumentException("Skip count must be >= 0", nameof(count));
        _skip = count;
        return this;
    }

    /// <summary>
    /// Takes a number of records (pagination).
    /// </summary>
    public QueryBuilder<T> Take(int count)
    {
        if (count <= 0) throw new ArgumentException("Take count must be > 0", nameof(count));
        _take = count;
        return this;
    }

    /// <summary>
    /// Applies pagination (skip and take).
    /// </summary>
    public QueryBuilder<T> Paginate(int pageNumber, int pageSize)
    {
        if (pageNumber < 1) throw new ArgumentException("Page number must be >= 1", nameof(pageNumber));
        if (pageSize <= 0) throw new ArgumentException("Page size must be > 0", nameof(pageSize));

        _skip = (pageNumber - 1) * pageSize;
        _take = pageSize;
        return this;
    }

    /// <summary>
    /// Builds the final query with all filters and options.
    /// </summary>
    public IQueryable<T> Build()
    {
        var query = _query;

        // Apply filter
        if (_filter != null)
            query = query.Where(_filter);

        // Apply ordering
        if (_orderBy != null)
            query = _orderBy(query);

        // Apply pagination
        if (_skip.HasValue)
            query = query.Skip(_skip.Value);

        if (_take.HasValue)
            query = query.Take(_take.Value);

        return query;
    }

    /// <summary>
    /// Executes the query and returns all results asynchronously.
    /// </summary>
    public async Task<List<T>> ToListAsync(CancellationToken cancellationToken = default)
    {
        return await Build().ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Executes the query and returns the first result asynchronously.
    /// </summary>
    public async Task<T?> FirstOrDefaultAsync(CancellationToken cancellationToken = default)
    {
        return await Build().FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Executes the query and counts the results asynchronously.
    /// </summary>
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await Build().CountAsync(cancellationToken);
    }

    /// <summary>
    /// Checks if any record matches the query asynchronously.
    /// </summary>
    public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        return await Build().AnyAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the first result or throws if none found.
    /// </summary>
    public async Task<T> FirstAsync(CancellationToken cancellationToken = default)
    {
        return await Build().FirstAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the single result or throws if zero or more than one found.
    /// </summary>
    public async Task<T> SingleAsync(CancellationToken cancellationToken = default)
    {
        return await Build().SingleAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the single result or null if none found. Throws if more than one found.
    /// </summary>
    public async Task<T?> SingleOrDefaultAsync(CancellationToken cancellationToken = default)
    {
        return await Build().SingleOrDefaultAsync(cancellationToken);
    }
}

/// <summary>
/// Extension methods for creating QueryBuilder instances.
/// </summary>
public static class QueryBuilderExtensions
{
    /// <summary>
    /// Creates a new QueryBuilder for the given DbSet.
    /// </summary>
    public static QueryBuilder<T> Query<T>(this DbSet<T> dbSet) where T : class
    {
        return new QueryBuilder<T>(dbSet.AsQueryable());
    }

    /// <summary>
    /// Creates a new QueryBuilder from an IQueryable.
    /// </summary>
    public static QueryBuilder<T> Query<T>(this IQueryable<T> source) where T : class
    {
        return new QueryBuilder<T>(source);
    }
}
