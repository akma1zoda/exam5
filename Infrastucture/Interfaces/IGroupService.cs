using System;
using Infrastucture.Dtos.GroupDtos;

namespace Infrastucture.Interfaces;

public interface IGroupService
{
    Task<List<GetAllGroupsDto>> GetAllAsync();
    Task<GetAllGroupsDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateGroupDto groupDto);
    Task<bool> UpdateAsync(UpdateGroupDto groupDto);
    Task<bool> DeleteAsync(int id);
}
