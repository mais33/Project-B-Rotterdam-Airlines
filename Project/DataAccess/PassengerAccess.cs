using Microsoft.Data.Sqlite;

using Dapper;
public class PassengerAccess
{
    private readonly SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/database.db");

    private const string Table = "Passenger";


    public void CreateTable()
    {
        string sql = $@"CREATE TABLE IF NOT EXISTS {Table} (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            last_name TEXT,
            first_name TEXT,
            date_of_birth TEXT,
            passport_number TEXT
        )";
        _connection.Execute(sql);
    }
}