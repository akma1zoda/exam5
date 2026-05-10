using System;
using Infrastucture.Dtos.GroupDtos;
using Infrastucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[ApiController]
[Route("groups")]
public class GroupController
{
    private GroupService _group = new();
    [HttpGet]
    public async Task<List<GetAllGroupsDto>> GetAllGroups()
    {
        return await _group.GetAllAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<GetAllGroupsDto?> GetGroup(int id)
    {
        return await _group.GetByIdAsync(id);
    }
    [HttpPost]
    public async Task<bool> CreateGroup(CreateGroupDto groupDto)
    {
        return await _group.CreateAsync(groupDto);
    }
    [HttpPut("{id:int}")]
    public async Task<bool> UpdateGroup(int id, UpdateGroupDto groupDto)
    {
        groupDto.Id = id;
        return await _group.UpdateAsync(groupDto);
    }
    [HttpDelete("{id:int}")]
    public async Task<bool> Delete(int id)
    {
        return await _group.DeleteAsync(id);
    }
}
