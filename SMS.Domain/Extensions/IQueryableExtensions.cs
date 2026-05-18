using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Extensions
{
    public static class IQueryableExtensions
    {
        public static IQueryable<T> ApplySorting<T>(
            this IQueryable<T> query,
            string? sortBy,
            string sortOrder = "asc")
        {
            // No sorting requested

            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return query;
            }

            // Find property

            var property = typeof(T)
                .GetProperties()
                .FirstOrDefault(p =>
                    p.Name.Equals(
                        sortBy,
                        StringComparison.OrdinalIgnoreCase));

            // Invalid property

            if (property == null)
            {
                return query;
            }

            // Apply sorting

            return sortOrder.ToLower() == "desc"

                ? query.OrderByDescending(x =>
                    EF.Property<object>(
                        x,
                        property.Name))

                : query.OrderBy(x =>
                    EF.Property<object>(
                        x,
                        property.Name));
        }
    }
}
