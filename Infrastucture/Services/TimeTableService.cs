using System;
using Dapper;
using Infrastucture.Data;
using Infrastucture.Dtos.TimeTableDto;
using Infrastucture.Interfaces;

namespace Infrastucture.Services;

public class TimeTableService : ITimeTableService
{
    private readonly DataContext context = new();
    public async Task<bool> CreateAsync(CreateTimeTableDto timeTableDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (timeTableDto.FromTime >= timeTableDto.ToTime)
        {
            System.Console.WriteLine("From time to time is not correct");
            return false;
        }
        var check = "select * from timetable where groupid=@groupid and dayofweek=@dayofweek";
        var exists = await connection.QuerySingleOrDefaultAsync<CreateTimeTableDto>(check, timeTableDto);
        if (exists != null)
        {
            Console.WriteLine("Timetable already exists");
            return false;
        }
        var sql = "insert into timetable (dayofweek,fromtime,totime,groupid) values (@dayofweek,@fromtime,@totime,@groupid)";
        var res = await connection.ExecuteAsync(sql, timeTableDto);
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
        var sql = "delete from timetable where id=@id";
        var res = await connection.ExecuteAsync(sql, new { id });
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully deleted");
        return true;
    }

    public async Task<List<GetAllTimeTableDto>> GetByGroupIdAsync(int groupId)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from timetable where groupid=@groupid";
        var res = await connection.QueryAsync<GetAllTimeTableDto>(sql, new { groupId });
        return res.ToList();
    }

    public async Task<bool> UpdateAsync(UpdateTimeTableDto timeTableDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "update timetable set dayofweek=@dayofweek,fromtime=@fromtime,totime=@totime,groupid=@groupid where id=@id";
        var res = await connection.ExecuteAsync(sql, timeTableDto);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully updated");
        return true;
    }
}

