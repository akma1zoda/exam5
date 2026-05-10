using System;
using Domain.Models;
using Infrastucture.Dtos.StudentDtos;

namespace Infrastucture.Interfaces;

public interface IStudentService
{
    Task<List<GetAllStudentDto>> GetAllAsync();
    Task<GetAllStudentDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateStudentDto studentDto);
    Task<bool> UpdateAsync(UpdateStudentDto studentDto);
    Task<bool> DeleteAsync(int id);
}
