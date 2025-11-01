 using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AcademyApiOnion.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Infrastructure.Repositories
{
    public class StudentRepository : EfCoreRepositoryAsync<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        //public override async Task<IList<Student>> GetAllAsync(Expression<Func<Student, bool>>? predicate = null)
        //{
        //    IQueryable<Student> query = DbContext.Students;

        //    if (predicate != null)
        //    {
        //        query = query.Where(predicate);
        //    }

        //    query = query.Include(s => s.Group);

        //    return await query.ToListAsync();
        //}
         
    }
}
