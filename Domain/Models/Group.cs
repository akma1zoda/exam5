using System;

namespace Domain.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
