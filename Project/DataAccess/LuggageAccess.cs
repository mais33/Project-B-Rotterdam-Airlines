using Microsoft.Data.Sqlite;
using Dapper;

public class LuggageAccess : IDataAccess<LuggageModel>
{
    private readonly SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/database.db");

    private const string Table = "Luggage";

    public void CreateTable()
    {
        string sql = @"
            CREATE TABLE IF NOT EXISTS Luggage (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                ticket_id INTEGER,
                weight INTEGER,
                price REAL,
                FOREIGN KEY (ticket_id) REFERENCES Ticket(id)
            );";

        _connection.Execute(sql);
    }

    public Int64 GetFirstTicketIdForReservation(Int64 reservationId)
    {
        string sql = @"
            SELECT id
            FROM Ticket
            WHERE reservation_id = @ReservationId
            ORDER BY id ASC
            LIMIT 1;";

        return _connection.QueryFirstOrDefault<Int64>(
            sql,
            new { ReservationId = reservationId }
        );
    }

    public Int64 AddLuggage(LuggageModel luggage)
    {
        CreateTable();

        string sql = @"
            INSERT INTO Luggage (ticket_id, weight, price)
            VALUES (@TicketId, @Weight, @Price);
            SELECT last_insert_rowid();";

        luggage.Id = _connection.ExecuteScalar<Int64>(sql, luggage);
        return luggage.Id;
    }

    public void AddLuggagePriceToReservation(Int64 reservationId, double luggageTotal)
    {
        string sql = @"
            UPDATE Reservation
            SET ticket_price = ticket_price + @LuggageTotal
            WHERE id = @ReservationId;";

        _connection.Execute(
            sql,
            new { LuggageTotal = luggageTotal, ReservationId = reservationId }
        );
    }

    public List<LuggageModel> GetByTicketId(Int64 ticketId)
    {
        CreateTable();

        string sql = @"
            SELECT
                id AS Id,
                ticket_id AS TicketId,
                weight AS Weight,
                price AS Price
            FROM Luggage
            WHERE ticket_id = @TicketId;";

        return _connection.Query<LuggageModel>(
            sql,
            new { TicketId = ticketId }
        ).ToList();
    }

    public LuggageModel? GetById(Int64 id)
    {

        string sql = $@"SELECT 
                id AS Id, 
                ticket_id AS TicketId, 
                weight AS Weight, 
                price AS Price 
            FROM {Table} 
            WHERE id = @Id;";

        return _connection.QueryFirstOrDefault<LuggageModel>(sql, new { Id = id });
    }

    public void Write(LuggageModel luggage)
    {
        AddLuggage(luggage);
    }
}
