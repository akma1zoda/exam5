using System;

namespace Infrastucture.Dtos.TimeTableDto;

public class GetAllTimeTableDto
{
    public int Id { get; set; }
    public int DayOfWeek { get; set; }
    public TimeOnly FromTime { get; set; }
    public TimeOnly ToTime { get; set; }
    public int GroupId { get; set; }
}
