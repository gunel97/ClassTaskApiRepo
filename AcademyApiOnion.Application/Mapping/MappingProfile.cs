using AcademyApiOnion.Application.Dtos.GroupDtos;
using AcademyApiOnion.Application.Dtos.Pagination;
using AcademyApiOnion.Application.Dtos.StudentDtos;
using AcademyApiOnion.Application.Dtos.TeacherDtos;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Pagination;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(x => x.GroupName, opt => opt.MapFrom(src => src.Group == null ? "" : src.Group.Name))
                .ReverseMap();
            CreateMap<Student, CreateStudentDto>().ReverseMap();
            CreateMap<Student, UpdateStudentDto>().ReverseMap();

            CreateMap<PageResult<Student>, PageResultDto<StudentDto>>().ReverseMap();
            CreateMap<PageResult<Teacher>, PageResultDto<TeacherDto>>().ReverseMap();
            CreateMap<PageResult<Group>, PageResultDto<GroupDto>>().ReverseMap();

            CreateMap<Group, GroupDto>()
                .ForMember(x=>x.TeacherNames, opt=>opt.MapFrom(src=>src.TeacherGroups.Select(t=>t.Teacher!=null ? t.Teacher.FirstName + " " + t.Teacher.LastName : "" ).ToList()))
                .ReverseMap();
            CreateMap<Group, CreateGroupDto>().ReverseMap();
            CreateMap<Group, UpdateGroupDto>().ReverseMap();

            CreateMap<Teacher, TeacherDto>()
                .ForMember(x => x.GroupNames, opt => opt.MapFrom(src => src.TeacherGroups.Select(g => g.Group != null ? g.Group.Name : "").ToList()))
                .ReverseMap();
            CreateMap<Teacher, CreateTeacherDto>().ReverseMap();
            CreateMap<Teacher, UpdateTeacherDto>().ReverseMap();
        }
    }
}
