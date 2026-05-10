using System;

namespace Infrastucture.Dtos.StudentDtos;

public class CreateStudentDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
}
