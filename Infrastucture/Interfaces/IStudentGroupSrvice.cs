using System;
using Domain.Models;
using Infrastucture.Dtos.StudentDtos;

namespace Infrastucture.Interfaces;

public interface IStudentGroupService
{
    Task<List<StudentGroup>> GetStudentGroupsAsync();
    Task<bool> AddStudentGroupAsync(StudentGroup studentGroups);
    Task<bool> DeleteStudentGroupAsync(int id);
}
