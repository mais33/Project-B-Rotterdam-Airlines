
using Microsoft.Data.Sqlite;
using Dapper;

public class FoodAccess
{
    private readonly string _connectionString =
        "Data Source=DataSources/database.db";
    public void CreateTable()
    {
        using SqliteConnection connection =
            new SqliteConnection(_connectionString);

        string sql = @"CREATE TABLE IF NOT EXISTS Food (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT,
            category TEXT,
            price REAL
        )";
        connection.Execute(sql);
    }

    public void SeedFood()
    {
        using SqliteConnection connection =
            new SqliteConnection(_connectionString);

        string sql = @"
            INSERT INTO Food (name, category, price) 
            VALUES (@Name, @Category, @Price);";

        var Planes = new[]
        {
            new { Name = "Chips", Category = "Warm Meals", Price = 2.5 },
            new { Name = "Chocolate", Category = "Warm Meals", Price = 2.0 },
            new { Name = "Cookies", Category = "Warm Meals", Price = 2.5 },
            new { Name = "Sandwich", Category = "Warm Meals", Price = 4.5 },
            new { Name = "Nuts", Category = "Warm Meals", Price = 3.0 },
            new { Name = "Muffin", Category = "Warm Meals", Price = 3.5 },
            new { Name = "Water", Category = "Warm Meals", Price = 2.0 },
            new { Name = "Cola", Category = "Warm Meals", Price = 3.0 },
            new { Name = "Fanta", Category = "Warm Meals", Price = 3.0},
            new { Name = "Orange Juice", Category = "Warm Meals", Price = 3.5 },
            new { Name = "Coffee", Category = "Warm Meals", Price = 3.0},
            new { Name = "Tea", Category = "Warm Meals", Price = 2.5 },
        };

        connection.Execute(sql, Planes);
    }

    // Retrieves all food and drink items.
    public List<FoodModel> GetAllFood()
    {
        using SqliteConnection connection =
            new SqliteConnection(_connectionString);

        const string sql = @"
            SELECT id, name, category, price
            FROM Food
            ORDER BY id";

        return connection.Query<FoodModel>(sql).ToList();
    }
}
