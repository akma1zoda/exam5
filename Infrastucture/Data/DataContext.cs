using System;
using System.Xml;
using Npgsql;

namespace Infrastucture.Data;

public class DataContext
{
    private const string connectionString = "Host=localhost;Database=examm;Username=postgres;Password=12345;";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    } 
}
