using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AcademyApiOnion.Infrastructure.DataContext;

namespace AcademyApiOnion.Infrastructure.Repositories
{
    public class TeacherGroupRepository : EfCoreRepositoryAsync<TeacherGroup>, ITeacherGroupRepository
    {
        public TeacherGroupRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
