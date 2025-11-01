using AcademyApiOnion.Application.Dtos.TeacherDtos;
using AcademyApiOnion.Domain.Entities;

namespace AcademyApiOnion.Application.Services.Interfaces
{
    public interface ITeacherService :ICrudServiceAsync<TeacherDto, CreateTeacherDto, UpdateTeacherDto, Teacher> { }
}
