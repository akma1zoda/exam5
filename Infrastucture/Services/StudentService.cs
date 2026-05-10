using System;
using Dapper;
using Infrastucture.Data;
using Infrastucture.Dtos.StudentDtos;
using Infrastucture.Interfaces;

namespace Infrastucture.Services;

public class StudentService : IStudentService
{
    private readonly DataContext context = new();
    public async Task<bool> CreateAsync(CreateStudentDto studentDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(studentDto.FirstName))
        {
            System.Console.WriteLine("FirstName is requared");
            return false;
        }
        var check1 = "select * from students where email=@email";
        var exists1 = await connection.QuerySingleOrDefaultAsync<GetAllStudentDto>(check1, studentDto);
        if (exists1 != null)
        {
            System.Console.WriteLine("Email exists");
            return false;
        }
        var check2 = "select * from students where phone=@phone";
        var exists2 = await connection.QuerySingleOrDefaultAsync<GetAllStudentDto>(check2, studentDto);
        if (exists2 != null)
        {
            System.Console.WriteLine("Phone exists");
            return false;
        }
        var sql = "insert into students(firstname,lastname,phone,email) values(@firstname,@lastname,@phone,@email)";
        var res = await connection.ExecuteAsync(sql, studentDto);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully added");
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var check = "select * from students where id=@id";
        var exists = await connection.QueryFirstOrDefaultAsync<GetAllStudentDto>(check, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Not founded");
            return false;
        }
        var sql = "delete from students where id=@id";
        var res = await connection.ExecuteAsync(sql, new { id });
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Succesfully deleted");
        return true;
    }

    public async Task<List<GetAllStudentDto>> GetAllAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from students";
        var res = await connection.QueryAsync<GetAllStudentDto>(sql);
        return res.ToList();
    }

    public async Task<GetAllStudentDto?> GetByIdAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from students where id=@id";
        var res = await connection.QueryFirstOrDefaultAsync<GetAllStudentDto>(sql, new { id });
        if(res == null)
        {
            System.Console.WriteLine("Not founded");
            return null;
        }
        return res;
    }

    public async Task<bool> UpdateAsync(UpdateStudentDto studentDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(studentDto.FirstName))
        {
            System.Console.WriteLine("FirstName is requared");
            return false;
        }
        var check1 = "select * from students where email=@email";
        var exists1 = await connection.QuerySingleOrDefaultAsync<GetAllStudentDto>(check1, studentDto);
        if (exists1 != null)
        {
            System.Console.WriteLine("Email exists");
            return false;
        }
        var check2 = "select * from students where phone=@phone";
        var exists2 = await connection.QuerySingleOrDefaultAsync<GetAllStudentDto>(check2, studentDto);
        if (exists2 != null)
        {
            System.Console.WriteLine("Phone exists");
            return false;
        }
        var sql = "update students set firstname=@firstname, lastname=@lastname, email=@email, phone=@phone where id=@id";
        var res = await connection.ExecuteAsync(sql, studentDto);
        if(res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully added");
        return true;
    }
}
