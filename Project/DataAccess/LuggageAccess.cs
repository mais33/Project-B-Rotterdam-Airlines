using Microsoft.Data.Sqlite;

using Dapper;
public class LuggageAccess
{
    private readonly SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/database.db");

    private const string Table = "Luggage";
    public void CreateTable()
    {
        string sql = $@"CREATE TABLE IF NOT EXISTS {Table} (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            ticket_id INTEGER,
            max_weight INTEGER,
            price REAL,
            FOREIGN KEY (ticket_id) REFERENCES Ticket(id)
        )";
        _connection.Execute(sql);
    }
}