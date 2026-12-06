
using Microsoft.Data.Sqlite;
using Dapper;

public class FoodOrderAccess
{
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
}
