using System;
using Dapper;
using Domain.Models;
using Infrastucture.Data;
using Infrastucture.Interfaces;

namespace Infrastucture.Services;

public class StudentGroupService : IStudentGroupService
{
    private readonly DataContext context = new();
    public async Task<bool> AddStudentGroupAsync(StudentGroup studentGroups)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var check = "select * from studentgroups where studentid=@studentid and groupid=@groupid";
        var exists = await connection.QuerySingleOrDefaultAsync<StudentGroup>(check, studentGroups);
        if (exists != null)
        {
            System.Console.WriteLine("Student group already exists");
            return false;
        }
        var sql = "insert into studentgroups (studentid,groupid,joineddate) values (@studentid,@groupid,now())";
        var res = await connection.ExecuteAsync(sql, studentGroups);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }   
        System.Console.WriteLine("Successfully added");
        return true;
    }

    public async Task<bool> DeleteStudentGroupAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "delete from studentgroups where id = @id";
        var res = await connection.ExecuteAsync(sql, new { id });
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully deleted");
        return true;
    }
    

    public async Task<List<StudentGroup>> GetStudentGroupsAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from studentgroups";
        var res = await connection.QueryAsync<StudentGroup>(sql);
        return res.ToList();
    }
}
