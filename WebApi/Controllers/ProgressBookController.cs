using System;
using Infrastucture.Dtos.ProgressBookDto;
using Infrastucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[ApiController]
public class ProgressBookController
{
    private ProgressBookService _progressBook = new();
    [HttpPost("progress")]
    public async Task<bool> CreateProgressBook(CreateProgressBookDto progressBookDto)
    {
        return await _progressBook.CreateAsync(progressBookDto);
    }
    [HttpPut("progress/{id:int}")]
    public async Task<bool> UpdateProgressBook(int id, UpdateProgressBookDto progressBookDto)
    {
        progressBookDto.Id = id;
        return await _progressBook.UpdateAsync(progressBookDto);
    }
    [HttpGet("students/{studentId:int}/progress")]
    public async Task<List<GetAllProgressBookDto>> GetProgressBookByStudentId(int studentId)
    {
        return await _progressBook.GetByStudentIdAsync(studentId);
    }
    [HttpGet("groups/{groupId:int}/progress")]
    public async Task<List<GetAllProgressBookDto>> GetProgressBookByGroupId(int groupId)
    {
        return await _progressBook.GetByGroupIdAsync(groupId);
    }
}
