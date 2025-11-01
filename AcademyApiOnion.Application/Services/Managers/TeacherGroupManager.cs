using AcademyApiOnion.Application.Dtos.TeacherGroupDtos;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AutoMapper;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class TeacherGroupManager : CrudManager<TeacherGroupDto, CreateTeacherGroupDto, UpdateTeacherGroupDto, TeacherGroup>
, ITeacherGroupService
    {
        private readonly ITeacherGroupRepository _teacherGroupRepository;

        public TeacherGroupManager(IMapper mapper, IRepositoryAsync<TeacherGroup> repositoryAsync, ITeacherGroupRepository teacherGroupRepository) : base(mapper, repositoryAsync)
        {
            _teacherGroupRepository = teacherGroupRepository;
        }
    }
}
