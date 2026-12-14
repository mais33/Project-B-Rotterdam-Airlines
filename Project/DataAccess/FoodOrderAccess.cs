using Microsoft.Data.Sqlite;
using Dapper;

public class FoodOrderAccess : IDataAccess<FoodOrderModel>
{
    private readonly string _connectionString = "Data Source=DataSources/database.db";
    private const string Table = "FoodOrder";

    // Saves a food order within the reservation transaction.
    public void AddFoodOrder(
        FoodOrderModel order,
        SqliteConnection connection,
        SqliteTransaction transaction)
    {
        const string sql = @"
            INSERT INTO FoodOrder
                (ticket_id, food_id, quantity)
            VALUES
                (@TicketId, @FoodId, @Quantity)";

        connection.Execute(sql, order, transaction);
    }

    // Retrieves saved food orders for a specific ticket.
    public List<FoodOrderModel> GetFoodOrdersByTicketId(
        long ticketId)
    {
        using var connection = new SqliteConnection(
            "Data Source=DataSources/database.db");

        const string sql = @"
            SELECT
                id AS Id,
                ticket_id AS TicketId,
                food_id AS FoodId,
                quantity AS Quantity
            FROM FoodOrder
            WHERE ticket_id = @TicketId
            ORDER BY id";

        var rows = connection.Query(
            sql,
            new { TicketId = ticketId });

        List<FoodOrderModel> orders = new();

        foreach (var row in rows)
        {
            orders.Add(new FoodOrderModel(
                Convert.ToInt64(row.Id),
                Convert.ToInt64(row.TicketId),
                Convert.ToInt64(row.FoodId),
                Convert.ToInt32(row.Quantity)));
        }

        return orders;
    }

    public FoodOrderModel? GetById(Int64 id)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);

        const string sql = @"
            SELECT 
                id AS Id, 
                ticket_id AS TicketId, 
                food_id AS FoodId, 
                quantity AS Quantity 
            FROM FoodOrder 
            WHERE id = @Id";
        
        var row = connection.QueryFirstOrDefault(sql, new { Id = id });

        if (row == null) return null;

        return new FoodOrderModel(
            Convert.ToInt64(row.Id),
            Convert.ToInt64(row.TicketId),
            Convert.ToInt64(row.FoodId),
            Convert.ToInt32(row.Quantity));
    }

    public void Write(FoodOrderModel order)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);

        string sql = $@"INSERT INTO {Table} 
                (ticket_id, food_id, quantity) 
            VALUES 
                (@TicketId, @FoodId, @Quantity);";

        connection.Execute(sql, order);
    }
}