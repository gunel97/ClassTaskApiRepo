using AcademyApiOnion.Application.Dtos.GroupDtos;
using AcademyApiOnion.Application.Dtos.StudentDtos;
using AcademyApiOnion.Application.Dtos.TeacherGroupDtos;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace AcademyApiOnion.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;
       // private readonly ITeacherGroupService _teacherGroupService;

        public GroupController(IGroupService groupService/*, ITeacherGroupService teacherGroupService*/)
        {
            _groupService = groupService;
            //_teacherGroupService = teacherGroupService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filter, [FromQuery] string? includes)
        {
            Expression<Func<Group, bool>>? predicate = null;

            if (!string.IsNullOrEmpty(filter))
            {
                predicate = DynamicExpressionParser.ParseLambda<Group, bool>(
                    new ParsingConfig(), false, filter);
            }

            var groups = await _groupService.GetAllAsync(predicate, includes!);

            return Ok(groups);
        }

        [HttpGet("page")]
        public async Task<IActionResult> GetAllWithPagination([FromQuery] int page, int size)
        {
            var groups = await _groupService.GetAllWithPaginationAsync(page: page, size: size);

            return Ok(groups);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var group = await _groupService.GetByIdAsync(id);

            if (group == null)
            {
                return NotFound();
            }

            return Ok(group);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGroupDto createGroupDto)
        {
            var createdGroup = await _groupService.CreateAsync(createGroupDto);

            return CreatedAtAction(nameof(GetById), new { id = createdGroup.Id }, createdGroup);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGroupDto updategroupDto)
        {
            var updatedGroup = await _groupService.UpdateAsync(id, updategroupDto);
            if (updatedGroup == null)
            {
                return NotFound();
            }
            return Ok(updatedGroup);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _groupService.DeleteAsync(id);
            return NoContent();
        }

        //[HttpPost("addTeacher")]
        //public async Task<IActionResult> AddTeacherGroup([FromBody] CreateTeacherGroupDto createDto)
        //{
        //    var createdTeacherGroup = await _teacherGroupService.CreateAsync(createDto);

        //    return CreatedAtAction(nameof(GetById), new { id = createdTeacherGroup.Id }, createdTeacherGroup);
        //}
    }
}
