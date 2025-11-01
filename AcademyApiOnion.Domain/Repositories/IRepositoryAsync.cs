using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Domain.Repositories
{
    public interface IRepositoryAsync<T> where T : Entity
    {
        Task<IList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate=null, params string[] includes);
        Task<PageResult<T>> GetAllWithPaginationAsync(Expression<Func<T, bool>>? predicate = null, int page = 1, int size = 10, params string[] includes);
        Task<T?> GetByIdAsync(int id);
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate, params string[] includes);
        Task<T?> CreateAsync(T entity);
        Task<T?> UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
