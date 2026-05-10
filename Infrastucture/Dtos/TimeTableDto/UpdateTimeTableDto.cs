using System;

namespace Infrastucture.Dtos.TimeTableDto;

public class UpdateTimeTableDto
{
    public int Id { get; set; }
    public int DayOfWeek { get; set; }
    public TimeSpan FromTime { get; set; }
    public TimeSpan ToTime { get; set; }
    public int GroupId { get; set; }
}
