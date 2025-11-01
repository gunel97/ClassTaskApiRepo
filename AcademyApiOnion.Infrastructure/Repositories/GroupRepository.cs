using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AcademyApiOnion.Infrastructure.DataContext;

namespace AcademyApiOnion.Infrastructure.Repositories
{
    public class GroupRepository : EfCoreRepositoryAsync<Group>, IGroupRepository
    {
        public GroupRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
