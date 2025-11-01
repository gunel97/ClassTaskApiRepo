using AcademyApiOnion.Application.Dtos.GroupDtos;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AutoMapper;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class GroupManager : CrudManager<GroupDto, CreateGroupDto, UpdateGroupDto, Group>
        , IGroupService
    {
        private readonly IGroupRepository _groupRepository;

        public GroupManager(IMapper mapper, IRepositoryAsync<Group> repositoryAsync, IGroupRepository groupRepository) : base(mapper, repositoryAsync)
        {
            _groupRepository = groupRepository;
        }
    }
}
