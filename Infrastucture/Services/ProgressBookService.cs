using System;
using Dapper;
using Domain.Models;
using Infrastucture.Data;
using Infrastucture.Dtos.BonusDtos;
using Infrastucture.Dtos.ProgressBookDto;
using Infrastucture.Interfaces;

namespace Infrastucture.Services;

public class ProgressBookService : IProgressBookService
{
    private readonly DataContext context = new();
    public async Task<bool> CreateAsync(CreateProgressBookDto progressBookDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var check1 = "select * from students where id=@studentid";
        var exists1 = await connection.QuerySingleOrDefaultAsync<Student>(check1, new { progressBookDto.StudentId });
        if (exists1 == null)
        {
            System.Console.WriteLine("Student not found");
            return false;
        }
        var check2 = "select * from studentgroups where studentid=@studentid and groupid=@groupid";
        var exists2 = await connection.QuerySingleOrDefaultAsync<StudentGroup>(check2, progressBookDto);
        if (exists2 == null)
        {
            System.Console.WriteLine("Student is not in this group");
            return false;
        }
        if (progressBookDto.Grade < 1 || progressBookDto.Grade > 5)
        {
            System.Console.WriteLine("Grade must be greater 1 and smaller 5");
            return false;
        }
        if (progressBookDto.LateMinutes < 0 || progressBookDto.LateMinutes > 120)
        {
            System.Console.WriteLine("Late minutes is not correct");
            return false;
        }
        var sql = "insert into progressbook (studentid,groupid,IsAttended,grade,lateminutes) values (@studentid,@groupid,@IsAttended,@grade,@lateminutes)";
        var res = await connection.ExecuteAsync(sql, progressBookDto);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully added");
        return true;
    }

    public async Task<List<GetAllProgressBookDto>> GetByGroupIdAsync(int groupId)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from progressbook where groupid=@groupid";
        var res = await connection.QueryAsync<GetAllProgressBookDto>(sql, new { groupId });
        return res.ToList();
    }

    public async Task<List<GetAllProgressBookDto>> GetByStudentIdAsync(int studentId)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from progressbook where studentid=@studentid";
        var res = await connection.QueryAsync<GetAllProgressBookDto>(sql, new { studentId });
        return res.ToList();
    }

    public async Task<bool> UpdateAsync(UpdateProgressBookDto progressBookDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "update progressbook set grade=@grade,studentid=@studentid,isattended=@isattended,groupid=@groupid,lateminutes=@lateminutes where id=@id";
        var res = await connection.ExecuteAsync(sql, progressBookDto);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully updated");
        return true;
    }

   public async Task<GetStudentAvarageGradeDto?> GetStudentAvarageGradeAsync(int studentId)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = @"select studentid, avg(grade) 
             from progressbook 
             where studentid=@studentid 
             group by studentid";
        var res = await connection.QuerySingleOrDefaultAsync<GetStudentAvarageGradeDto>(sql, new { studentId });
        return res;
    }
}
