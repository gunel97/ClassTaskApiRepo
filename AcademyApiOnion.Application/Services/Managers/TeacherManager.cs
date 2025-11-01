using AcademyApiOnion.Application.Dtos.TeacherDtos;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AutoMapper;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class TeacherManager : CrudManager<TeacherDto, CreateTeacherDto, UpdateTeacherDto, Teacher>
    , ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherManager(IMapper mapper, IRepositoryAsync<Teacher> repositoryAsync, ITeacherRepository teacherRepository) : base(mapper, repositoryAsync)
        {
            _teacherRepository = teacherRepository;
        }
    }
}
