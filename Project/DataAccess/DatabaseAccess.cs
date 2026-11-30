using Microsoft.Data.Sqlite;
using Dapper;

public class DatabaseAccess
{
    private readonly string _databasePath;
    private readonly SqliteConnection _connection;

    public DatabaseAccess() : this("DataSources/database.db")
    {
    }

    public DatabaseAccess(string databasePath)
    {
        _databasePath = databasePath;
        _connection = new SqliteConnection($"Data Source={_databasePath}");
    }

    public void CreateTables()
    {
        string? directory = Path.GetDirectoryName(_databasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string[] tableQueries =
        {
            @"CREATE TABLE IF NOT EXISTS Account (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                first_name TEXT,
                last_name TEXT,
                email TEXT,
                phone_number TEXT,
                role INTEGER,
                is_blocked BOOLEAN,
                password TEXT
            );",

            @"CREATE TABLE IF NOT EXISTS Airport (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                city TEXT,
                name TEXT
            );",

            @"CREATE TABLE IF NOT EXISTS Plane (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT,
                model TEXT
            );",

            @"CREATE TABLE IF NOT EXISTS Flight (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                plane_id INTEGER,
                destination_id INTEGER,
                start_airport_id INTEGER,
                price REAL,
                arrival_datetime TEXT,
                departure_datetime TEXT,
                FOREIGN KEY (plane_id) REFERENCES Plane(id),
                FOREIGN KEY (destination_id) REFERENCES Airport(id),
                FOREIGN KEY (start_airport_id) REFERENCES Airport(id)
            );",

            @"CREATE TABLE IF NOT EXISTS Seat (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                plane_id INTEGER,
                seat_number TEXT,
                row_number INTEGER,
                price REAL,
                is_reserved BOOLEAN,
                tier INTEGER,
                FOREIGN KEY (plane_id) REFERENCES Plane(id)
            );",

            @"CREATE TABLE IF NOT EXISTS Passenger (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                first_name TEXT,
                last_name TEXT,
                date_of_birth TEXT,
                passport_number TEXT
            );",

            @"CREATE TABLE IF NOT EXISTS Reservation (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                account_id INTEGER,
                flight_id INTEGER,
                ticket_price REAL,
                status TEXT,
                booking_group_id INTEGER,
                FOREIGN KEY (account_id) REFERENCES Account(id),
                FOREIGN KEY (flight_id) REFERENCES Flight(id)
            );",

            @"CREATE TABLE IF NOT EXISTS Ticket (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                passenger_id INTEGER,
                reservation_id INTEGER,
                seat_id INTEGER,
                FOREIGN KEY (passenger_id) REFERENCES Passenger(id),
                FOREIGN KEY (reservation_id) REFERENCES Reservation(id),
                FOREIGN KEY (seat_id) REFERENCES Seat(id)
            );",

            @"CREATE TABLE IF NOT EXISTS Food (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT,
                category TEXT,
                price REAL
            );",

            @"CREATE TABLE IF NOT EXISTS FoodOrder (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                ticket_id INTEGER,
                food_id INTEGER,
                quantity INTEGER,
                unit_price REAL,
                FOREIGN KEY (ticket_id) REFERENCES Ticket(id),
                FOREIGN KEY (food_id) REFERENCES Food(id)
            );",

            @"CREATE TABLE IF NOT EXISTS Luggage (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                ticket_id INTEGER,
                weight INTEGER,
                price REAL,
                FOREIGN KEY (ticket_id) REFERENCES Ticket(id)
            );"
        };

        foreach (string sql in tableQueries)
        {
            _connection.Execute(sql);
        }
    }
}
