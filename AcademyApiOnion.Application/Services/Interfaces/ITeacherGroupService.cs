using AcademyApiOnion.Application.Dtos.TeacherGroupDtos;
using AcademyApiOnion.Domain.Entities;

namespace AcademyApiOnion.Application.Services.Interfaces
{
    public interface ITeacherGroupService : ICrudServiceAsync<TeacherGroupDto, CreateTeacherGroupDto, UpdateTeacherGroupDto, TeacherGroup> { }
}
