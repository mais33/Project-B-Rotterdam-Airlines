using Microsoft.Data.Sqlite;
using Dapper;

public class FoodOrderAccess
{
    public void CreateTable()
    {
        using var connection = new SqliteConnection(
            "Data Source=DataSources/database.db");

        string sql = @"CREATE TABLE IF NOT EXISTS FoodOrder (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        ticket_id INTEGER,
        food_id INTEGER,
        quantity INTEGER,
        FOREIGN KEY (ticket_id) REFERENCES Ticket(id),
        FOREIGN KEY (food_id) REFERENCES Food(id)
        )";
        connection.Execute(sql);
    }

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
}