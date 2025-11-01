using AcademyApiOnion.Application.Dtos.StudentDtos;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;

namespace AcademyApiOnion.Application.Services.Interfaces
{
    public interface IStudentService:ICrudServiceAsync<StudentDto, CreateStudentDto, UpdateStudentDto, Student> { }
}
