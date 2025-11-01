using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Pagination;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AcademyApiOnion.Infrastructure.ExtensionMethods
{
    internal static class QueryableExtensions
    {
        internal static IQueryable<T> ApplyIncludes<T>(this IQueryable<T> query, params string[] includes)
            where T:Entity
        {
            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    if (!string.IsNullOrEmpty(include))
                    {
                        query = query.Include(include);
                    }
                }
            }

            return query;
        }

        internal static async Task<PageResult<T>> ToPageResultAsync<T>(this IQueryable<T> query, int page, int pageSize)
            where T : Entity
        {
            var totalCount = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PageResult<T>
            {
                Data = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
