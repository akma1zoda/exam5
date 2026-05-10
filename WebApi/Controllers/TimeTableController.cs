using System;
using Infrastucture.Dtos.TimeTableDto;
using Infrastucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[ApiController]
public class TimeTableController
{
    private TimeTableService _timeTable = new();
    [HttpGet("groups/{groupId:int}/timetable")]
    public async Task<List<GetAllTimeTableDto>> GetTimeTableByGroupId(int groupId)
    {
        return await _timeTable.GetByGroupIdAsync(groupId);
    }
    [HttpPost("timetable")]
    public async Task<bool> CreateTimeTable(CreateTimeTableDto timeTableDto)
    {
        return await _timeTable.CreateAsync(timeTableDto);
    }
    [HttpPut("timetable/{id:int}")]
    public async Task<bool> UpdateTimeTable(int id, UpdateTimeTableDto timeTableDto)
    {
        timeTableDto.Id = id;
        return await _timeTable.UpdateAsync(timeTableDto);
    }
    [HttpDelete("timetable/{id:int}")]
    public async Task<bool> DeleteTimeTable(int id)
    {
        return await _timeTable.DeleteAsync(id);
    }
}
