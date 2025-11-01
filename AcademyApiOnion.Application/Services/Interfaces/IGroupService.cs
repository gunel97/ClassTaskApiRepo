using AcademyApiOnion.Application.Dtos.GroupDtos;
using AcademyApiOnion.Domain.Entities;

namespace AcademyApiOnion.Application.Services.Interfaces
{
    public interface IGroupService : ICrudServiceAsync<GroupDto, CreateGroupDto, UpdateGroupDto, Group> { }
}
