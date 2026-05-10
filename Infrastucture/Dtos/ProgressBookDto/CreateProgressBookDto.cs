using System;

namespace Infrastucture.Dtos.ProgressBookDto;

public class CreateProgressBookDto
{
    public int Grade { get; set; }
    public int StudentId { get; set; }
    public bool IsAttended { get; set; }
    public int GroupId { get; set; }
    public int LateMinutes { get; set; }
}
