using AcademyApiOnion.Application.Constants;
using AcademyApiOnion.Application.Dtos.StudentDtos;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class StudentManager : CrudManager<StudentDto, CreateStudentDto, UpdateStudentDto, Student>
        , IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IImageService _imageService;

        public StudentManager(IMapper mapper, IRepositoryAsync<Student> repositoryAsync, IStudentRepository studentRepository, IImageService imageService) : base(mapper, repositoryAsync)
        {
            _studentRepository = studentRepository;
            _imageService = imageService;
        }

        //public override async Task<IList<StudentDto>> GetAllAsync(Expression<Func<Student, bool>>? predicate=null)
        //{
        //    var students = await _studentRepository.GetAllAsync(predicate);

        //    return Mapper.Map<IList<StudentDto>>(students);


        //}

        public override async Task<StudentDto?> CreateAsync(CreateStudentDto createDto)
        {
            createDto.ImageName = await _imageService.SaveImageAsync(createDto.ImageFile!, FilePathConstants.StudentImagePath);

            return await base.CreateAsync(createDto);
        }
    }
}
