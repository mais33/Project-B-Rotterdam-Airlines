using Microsoft.Data.Sqlite;
using Dapper;

public class PlaneAccess
{

    private SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/database.db");

    private const string Table = "Plane";

    public void CreateTable()
    {
        string sql = @"CREATE TABLE IF NOT EXISTS Plane (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT,
            model TEXT
        )";
        _connection.Execute(sql);
    }

    public void SeedPlanes()
    {
        int planeCount = _connection.ExecuteScalar<int>("SELECT COUNT(1) FROM Plane;");

        if (planeCount == 0)
        {
            string sql = @"
                INSERT INTO Plane (name, model) 
                VALUES (@Name, @Model);";

            var Planes = new[]
            {
                new { Name = "Rotterdam Airlines 01", Model = "Boeing 737-800" },
                new { Name = "Rotterdam Airlines 02", Model = "Boeing 737-800" },
                new { Name = "Rotterdam Airlines 03", Model = "Boeing 737-800" },
                new { Name = "Rotterdam Airlines 05", Model = "Boeing 737-800" },
                new { Name = "Rotterdam Airlines 012", Model = "Boeing 737-800" },
                new { Name = "Rotterdam Airlines 06", Model = "Airbus A320" },
                new { Name = "Rotterdam Airlines 07", Model = "Embraer 190" }
            };

            _connection.Execute(sql, Planes);
        }
    }
    
    public List<PlaneModel> GetAllPlanes()
    {
        string sql = $@"SELECT
                           id AS Id,
                           name AS Name,
                           Model As model
                       FROM {Table}";

        return _connection.Query<PlaneModel>(sql).ToList();
    }

    public void UpdatePlaneName(PlaneModel plane)
    {
        string sql = @"UPDATE Plane 
                   SET name = @Name 
                   WHERE id = @Id";

        _connection.Execute(sql, new { Name = plane.Name, Id = plane.Id });
    }

    public void UpdatePlaneModel(PlaneModel plane)
    {
        string sql = @"UPDATE Plane 
                   SET model = @Model 
                   WHERE id = @Id";

        _connection.Execute(sql, new { Model = plane.Model, Id = plane.Id });
    }

    public PlaneModel? GetById(long id)
    {
        string sql = @"SELECT 
                          id AS Id, 
                          name AS Name, 
                          model AS Model 
                       FROM Plane 
                       WHERE id = @Id";

        return _connection.QueryFirstOrDefault<PlaneModel>(sql, new { Id = id });
    }

}