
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

        int foodCount = connection.ExecuteScalar<int>("SELECT COUNT(1) FROM Food;");
        if (foodCount == 0)
        {
            string sql = @"
                INSERT INTO Food (name, category, price) 
                VALUES (@Name, @Category, @Price);";

            var Food = new[]
            {
                new { Name = "Chips", Category = "Snacks", Price = 2.5 },
                new { Name = "Chocolate", Category = "Snacks", Price = 2.0 },
                new { Name = "Cookies", Category = "Snacks", Price = 2.5 },
                new { Name = "Sandwich", Category = "Snacks", Price = 4.5 },
                new { Name = "Nuts", Category = "Snacks", Price = 3.0 },
                new { Name = "Muffin", Category = "Snacks", Price = 3.5 },
                new { Name = "Water", Category = "Drinks", Price = 2.0 },
                new { Name = "Cola", Category = "Drinks", Price = 3.0 },
                new { Name = "Fanta", Category = "Drinks", Price = 3.0},
                new { Name = "Orange Juice", Category = "Drinks", Price = 3.5 },
                new { Name = "Coffee", Category = "Drinks", Price = 3.0},
                new { Name = "Tea", Category = "Drinks", Price = 2.5 },
            };

            connection.Execute(sql, Food);
        }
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
