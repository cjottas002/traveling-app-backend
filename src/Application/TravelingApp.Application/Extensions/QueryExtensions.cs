using System.Linq.Expressions;
using System.Reflection;

namespace TravelingApp.Application.Extensions
{
    public static class QueryExtensions
    {
        extension<TEntity>(IQueryable<TEntity> query) where TEntity : class
        {
            public IQueryable<TEntity> Page(int pageSize, int pageIndex, string? orderBy, bool ascending)
            {
                ArgumentNullException.ThrowIfNull(query);
                ThrowIfInvalidLimits(pageSize, pageIndex);

                var ordered = OrderByFields(query, orderBy, ascending);
                return TakePage(ordered, pageSize, pageIndex);
            }

            public IOrderedQueryable<TEntity> OrderBy(string fieldName)
            {
                return ApplyOrder(query, nameof(Queryable.OrderBy), fieldName);
            }

            private IOrderedQueryable<TEntity> ThenBy(string fieldName)
            {
                return ApplyOrder(query, nameof(Queryable.ThenBy), fieldName);
            }

            private IOrderedQueryable<TEntity> OrderByDescending(string fieldName)
            {
                return ApplyOrder(query, nameof(Queryable.OrderByDescending), fieldName);
            }

            private IOrderedQueryable<TEntity> ThenByDescending(string fieldName)
            {
                return ApplyOrder(query, nameof(Queryable.ThenByDescending), fieldName);
            }
        }

        private static void ThrowIfInvalidLimits(int pageSize, int pageIndex)
        {
            if (pageSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
            if (pageIndex <= 0)
                throw new ArgumentOutOfRangeException(nameof(pageIndex), "Page index must be greater than zero.");
        }

        private static IQueryable<TEntity> TakePage<TEntity>(IQueryable<TEntity> query, int pageSize, int pageIndex)
        {
            return query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        }

        private static IQueryable<TEntity> OrderByFields<TEntity>(IQueryable<TEntity> query, string? orderBy, bool ascending) where TEntity : class
        {
            var fields = SplitFields(orderBy);
            if (fields.Length == 0) return query;

            var ordered = ascending ? query.OrderBy(fields[0]) : query.OrderByDescending(fields[0]);
            foreach (var field in fields.Skip(1))
            {
                ordered = ascending ? ordered.ThenBy(field) : ordered.ThenByDescending(field);
            }

            return ordered;
        }

        /// <summary>Separa los campos de orden, delimitados por comas o puntos y comas.</summary>
        internal static string[] SplitFields(string? orderBy)
        {
            return orderBy?.Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];
        }

        private static IOrderedQueryable<TEntity> ApplyOrder<TEntity>(IQueryable<TEntity> query, string methodName, string fieldName) where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            if (string.IsNullOrWhiteSpace(fieldName)) throw new ArgumentException("Field name must be provided.", nameof(fieldName));

            var selector = CreateSelector<TEntity>(fieldName);
            var orderCall = Expression.Call(
                typeof(Queryable),
                methodName,
                [typeof(TEntity), selector.ReturnType],
                query.Expression,
                Expression.Quote(selector));

            return (IOrderedQueryable<TEntity>)query.Provider.CreateQuery(orderCall);
        }

        private static LambdaExpression CreateSelector<TEntity>(string propertyPath)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "e");
            Expression property = propertyPath.Split('.').Aggregate<string?, Expression>(parameter, (current, name) => Expression.MakeMemberAccess(current, FindProperty(current.Type, name)));
            return Expression.Lambda(property, parameter);
        }

        private static PropertyInfo FindProperty(Type type, string name)
        {
            return type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public)
                   ?? throw new InvalidOperationException($"No se encontró la propiedad '{name}' en el tipo {type.Name}.");
        }
    }
}
