using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace PharmacySystem.Common.Extensions.SoftDelete;

/// <summary>
/// Provides Entity Framework model-building helpers.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Adds a global query filter that excludes soft-deleted entities.
    /// </summary>
    /// <param name="modelBuilder">The Entity Framework model builder.</param>
    public static void ApplySoftDeleteQueryFilter(
        this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            ParameterExpression parameter =
                Expression.Parameter(entityType.ClrType, "entity");

            MemberExpression property = Expression.Property(
                parameter,
                nameof(ISoftDeletable.IsDeleted));

            LambdaExpression filter = Expression.Lambda(
                Expression.Equal(
                    property,
                    Expression.Constant(false)),
                parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
        }
    }
}
