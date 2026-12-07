using Microsoft.Data.Sqlite;

using Dapper;


public class AirportAccess
{
    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/database.db");

    public void CreateTable()
    {
        string sql = @"CREATE TABLE IF NOT EXISTS Airport (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            city TEXT,
            name TEXT
        )";
        _connection.Execute(sql);
    }

    public List<AirportModel> GetAll()
    {
        string sql = "SELECT id AS Id, city AS City, name AS Name FROM Airport";
        return _connection.Query<AirportModel>(sql).AsList();
    }

    public AirportModel GetById(Int64 id)
    {
        string sql = "SELECT id AS Id, city AS City, name AS Name FROM Airport WHERE id = @Id";
        return _connection.QueryFirstOrDefault<AirportModel>(sql, new { Id = id });
    }

    public AirportModel GetByName(string name)
    {
        string sql = "SELECT id AS Id, city AS City, name AS Name FROM Airport WHERE name = @Name";
        return _connection.QueryFirstOrDefault<AirportModel>(sql, new { Name = name });
    }
}
