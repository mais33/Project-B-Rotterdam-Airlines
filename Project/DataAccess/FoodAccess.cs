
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
