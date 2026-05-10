using System;
using Infrastucture.Dtos.BonusDtos;
using Infrastucture.Dtos.ProgressBookDto;

namespace Infrastucture.Interfaces;

public interface IProgressBookService
{
    Task<List<GetAllProgressBookDto>> GetByStudentIdAsync(int studentId);
    Task<List<GetAllProgressBookDto>> GetByGroupIdAsync(int groupId);
    Task<bool> CreateAsync(CreateProgressBookDto progressBookDto);
    Task<bool> UpdateAsync(UpdateProgressBookDto progressBookDto);
    Task<GetStudentAvarageGradeDto?> GetStudentAvarageGradeAsync(int studentId);
}
