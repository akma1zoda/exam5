using System;

namespace Infrastucture.Dtos.GroupDtos;

public class CreateGroupDto
{
    public string Name { get; set; } 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
