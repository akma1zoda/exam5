using System;
using System.Formats.Asn1;
using Dapper;
using Infrastucture.Data;
using Infrastucture.Dtos.GroupDtos;
using Infrastucture.Interfaces;

namespace Infrastucture.Services;

public class GroupService : IGroupService
{
    private readonly DataContext context = new();

    public async Task<bool> CreateAsync(CreateGroupDto groupDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(groupDto.Name))
        {
            System.Console.WriteLine("Name is requared");
            return false;
        }
        if (groupDto.StartDate > groupDto.EndDate)
        {
            System.Console.WriteLine("Start date and enddate is not correct");
            return false;
        }
        var check = "select * from groups where name=@name";
        var exists = await connection.QuerySingleOrDefaultAsync<GetAllGroupsDto>(check, groupDto);
        if (exists != null)
        {
            System.Console.WriteLine("Group with this name already exists");
            return false;
        }
        var sql = "insert into groups (name,startdate,enddate) values (@name,@startdate,@enddate)";
        var res = await connection.ExecuteAsync(sql, groupDto);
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
        var check = "select * from groups where id=@id";
        var exists = await connection.QuerySingleOrDefaultAsync<GetAllGroupsDto>(check, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Not founded");
            return false;
        }
        var sql = "delete from groups where id=@id";
        var res = await connection.ExecuteAsync(sql, new { id });
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully deleted");
        return true;
    }

    public async Task<List<GetAllGroupsDto>> GetAllAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from groups";
        var res = await connection.QueryAsync<GetAllGroupsDto>(sql);
        return res.ToList();
    }
    

    public async Task<GetAllGroupsDto?> GetByIdAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from groups where id=@id";
        var res = await connection.QuerySingleOrDefaultAsync<GetAllGroupsDto>(sql, new { id });
        if (res == null)
        {
            System.Console.WriteLine("Not founded");
            return null;
        }
        return res;
    }
    

    public async Task<bool> UpdateAsync(UpdateGroupDto groupDto)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(groupDto.Name))
        {
            System.Console.WriteLine("Name is requared");
            return false;
        }
        if (groupDto.StartDate > groupDto.EndDate)
        {
            System.Console.WriteLine("Start date and enddate is not correct");
            return false;
        }
        var check = "select * from groups where id=@id";
        var exists = await connection.QuerySingleOrDefaultAsync<GetAllGroupsDto>(check, new { groupDto.Id });
        if (exists == null)
        {
            System.Console.WriteLine("Group with this id not exists");
            return false;
        }
        var sql = "update groups set name=@name,startdate=@startdate,enddate=@enddate where id=@id";
        var res = await connection.ExecuteAsync(sql, groupDto);
        if (res == 0)
        {
            System.Console.WriteLine("Failed");
            return false;
        }
        System.Console.WriteLine("Successfully updated");
        return true;
    }
}
