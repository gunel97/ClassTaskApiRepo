using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AcademyApiOnion.Infrastructure.DataContext;

namespace AcademyApiOnion.Infrastructure.Repositories
{
    public class TeacherRepository : EfCoreRepositoryAsync<Teacher>, ITeacherRepository
    {
        public TeacherRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
