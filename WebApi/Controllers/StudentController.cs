using System;
using Infrastucture.Dtos.StudentDtos;
using Infrastucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[ApiController]
[Route("students")]
public class StudentController
{
    private StudentService _student = new();
    [HttpGet]
    public async Task<List<GetAllStudentDto>> GetAllStudents()
    {
        return await _student.GetAllAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<GetAllStudentDto?> GetStudent(int id)
    {
        return await _student.GetByIdAsync(id);
    }
    [HttpPost]
    public async Task<bool> CreateStudent(CreateStudentDto studentDto)
    {
        return await _student.CreateAsync(studentDto);
    }
    [HttpPut("{id:int}")]
    public async Task<bool> UpdateStudent(int id, UpdateStudentDto studentDto)
    {
        studentDto.Id = id;
        return await _student.UpdateAsync(studentDto);
    }
    [HttpDelete("{id:int}")]
    public async Task<bool> Delete(int id)
    {
        return await _student.DeleteAsync(id);
    }
}
