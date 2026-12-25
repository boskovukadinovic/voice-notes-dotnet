using System.Linq.Expressions;
using System.Reflection;

namespace voice_notes_dotnet.Helpers;

public static class SortingHelper
{
    public static IQueryable<T> ApplySort<T>(
        IQueryable<T> source,
        string? sortBy,
        string? sortDirection,
        string defaultSortBy = "CreatedAt",
        bool defaultDescending = true)
    {
        var property = ResolveProperty<T>(sortBy) ?? ResolveProperty<T>(defaultSortBy);
        if (property is null)
        {
            return source;
        }

        var descending = string.IsNullOrWhiteSpace(sortBy)
            ? defaultDescending
            : string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase)
              || (string.IsNullOrWhiteSpace(sortDirection) && defaultDescending);

        var parameter = Expression.Parameter(typeof(T), "entity");
        var propertyAccess = Expression.Property(parameter, property);
        var lambda = Expression.Lambda(propertyAccess, parameter);

        var methodName = descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);
        var method = typeof(Queryable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(candidate => candidate.Name == methodName && candidate.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(T), property.PropertyType);

        return (IQueryable<T>)method.Invoke(null, [source, lambda])!;
    }

    private static PropertyInfo? ResolveProperty<T>(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return null;
        }

        return typeof(T).GetProperty(
            propertyName.Trim(),
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
    }
}
