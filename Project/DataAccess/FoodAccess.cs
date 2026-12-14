
using Microsoft.Data.Sqlite;
using Dapper;

public class FoodAccess : IDataAccess<FoodModel>
{
    private readonly string _connectionString =
        "Data Source=DataSources/database.db";

    private const string Table = "Food";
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

    public FoodModel? GetById(Int64 id)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);

        string sql = $"SELECT id, name, category, price FROM {Table} WHERE id = @Id";
        return connection.QueryFirstOrDefault<FoodModel>(sql, new { Id = id });
    }

    public void Write(FoodModel food)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);

        string sql = $@"INSERT INTO {Table} 
                (name, category, price) 
            VALUES 
                (@Name, @Category, @Price);";

        connection.Execute(sql, food);
    }
}
