using System;
using Infrastucture.Dtos.TimeTableDto;

namespace Infrastucture.Interfaces;

public interface ITimeTableService
{
    Task<List<GetAllTimeTableDto>> GetByGroupIdAsync(int groupId);
    Task<bool> CreateAsync(CreateTimeTableDto timeTableDto);
    Task<bool> UpdateAsync(UpdateTimeTableDto timeTableDto);
    Task<bool> DeleteAsync(int id);
}
