using Microsoft.Data.Sqlite;
using Dapper;

public class FlightAccess
{
    private SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/database.db");

    public void CreateTable()
    {
        string sql = @"CREATE TABLE IF NOT EXISTS Flight (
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
        )";
        _connection.Execute(sql);
    }

    public void SeedFlights()
    {
        string sql = @"
            INSERT INTO Flight (plane_id, destination_id, start_airport_id, price, arrival_datetime, departure_datetime) 
            VALUES (@PlaneId, @DestinationId, @StartAirportId, @Price, @ArrivalDatetime, @DepartureDatetime);";

        var Flights = new[]
        {
            // === ROTTERDAM (1) HUB ===
            new { PlaneId = 1, StartAirportId = 1, DestinationId = 2, Price = 69.99, DepartureDatetime = "2027-06-01 07:00:00", ArrivalDatetime = "2027-06-01 09:15:00" },
            new { PlaneId = 1, StartAirportId = 2, DestinationId = 1, Price = 74.99, DepartureDatetime = "2027-06-01 10:15:00", ArrivalDatetime = "2027-06-01 12:30:00" },
            new { PlaneId = 2, StartAirportId = 1, DestinationId = 3, Price = 49.99, DepartureDatetime = "2027-06-01 08:00:00", ArrivalDatetime = "2027-06-01 08:15:00" },
            new { PlaneId = 2, StartAirportId = 3, DestinationId = 1, Price = 54.99, DepartureDatetime = "2027-06-01 09:15:00", ArrivalDatetime = "2027-06-01 11:30:00" },
            new { PlaneId = 3, StartAirportId = 1, DestinationId = 4, Price = 89.99, DepartureDatetime = "2027-06-01 13:00:00", ArrivalDatetime = "2027-06-01 15:50:00" },
            new { PlaneId = 3, StartAirportId = 4, DestinationId = 1, Price = 89.99, DepartureDatetime = "2027-06-01 16:50:00", ArrivalDatetime = "2027-06-01 19:40:00" },
            new { PlaneId = 4, StartAirportId = 1, DestinationId = 5, Price = 79.50, DepartureDatetime = "2027-06-02 09:00:00", ArrivalDatetime = "2027-06-02 11:15:00" },
            new { PlaneId = 4, StartAirportId = 5, DestinationId = 1, Price = 79.50, DepartureDatetime = "2027-06-02 12:15:00", ArrivalDatetime = "2027-06-02 14:30:00" },
            new { PlaneId = 1, StartAirportId = 1, DestinationId = 6, Price = 129.99, DepartureDatetime = "2027-06-02 15:30:00", ArrivalDatetime = "2027-06-02 20:00:00" },
            new { PlaneId = 1, StartAirportId = 6, DestinationId = 1, Price = 134.99, DepartureDatetime = "2027-06-02 21:00:00", ArrivalDatetime = "2027-06-02 23:30:00" },
            new { PlaneId = 2, StartAirportId = 1, DestinationId = 7, Price = 59.99, DepartureDatetime = "2027-06-03 10:00:00", ArrivalDatetime = "2027-06-03 10:40:00" },
            new { PlaneId = 2, StartAirportId = 7, DestinationId = 1, Price = 59.99, DepartureDatetime = "2027-06-03 11:40:00", ArrivalDatetime = "2027-06-03 14:20:00" },

            // === BARCELONA (2) ROUTES ===
            new { PlaneId = 3, StartAirportId = 2, DestinationId = 3, Price = 65.00, DepartureDatetime = "2027-06-04 08:00:00", ArrivalDatetime = "2027-06-04 09:15:00" },
            new { PlaneId = 3, StartAirportId = 3, DestinationId = 2, Price = 65.00, DepartureDatetime = "2027-06-04 10:15:00", ArrivalDatetime = "2027-06-04 13:30:00" },
            new { PlaneId = 4, StartAirportId = 2, DestinationId = 4, Price = 45.00, DepartureDatetime = "2027-06-04 14:30:00", ArrivalDatetime = "2027-06-04 16:00:00" },
            new { PlaneId = 4, StartAirportId = 4, DestinationId = 2, Price = 45.00, DepartureDatetime = "2027-06-04 17:00:00", ArrivalDatetime = "2027-06-04 18:30:00" },
            new { PlaneId = 1, StartAirportId = 2, DestinationId = 5, Price = 55.00, DepartureDatetime = "2027-06-05 09:00:00", ArrivalDatetime = "2027-06-05 10:45:00" },
            new { PlaneId = 1, StartAirportId = 5, DestinationId = 2, Price = 55.00, DepartureDatetime = "2027-06-05 11:45:00", ArrivalDatetime = "2027-06-05 13:30:00" },
            new { PlaneId = 2, StartAirportId = 2, DestinationId = 6, Price = 110.00, DepartureDatetime = "2027-06-05 14:30:00", ArrivalDatetime = "2027-06-05 18:00:00" },
            new { PlaneId = 2, StartAirportId = 6, DestinationId = 2, Price = 110.00, DepartureDatetime = "2027-06-05 19:00:00", ArrivalDatetime = "2027-06-05 22:30:00" },
            new { PlaneId = 3, StartAirportId = 2, DestinationId = 7, Price = 75.00, DepartureDatetime = "2027-06-06 11:00:00", ArrivalDatetime = "2027-06-06 12:45:00" },
            new { PlaneId = 3, StartAirportId = 7, DestinationId = 2, Price = 75.00, DepartureDatetime = "2027-06-06 13:45:00", ArrivalDatetime = "2027-06-06 17:30:00" },

            // === LONDON (3) ROUTES ===
            new { PlaneId = 4, StartAirportId = 3, DestinationId = 4, Price = 85.00, DepartureDatetime = "2027-06-07 07:30:00", ArrivalDatetime = "2027-06-07 10:15:00" },
            new { PlaneId = 4, StartAirportId = 4, DestinationId = 3, Price = 85.00, DepartureDatetime = "2027-06-07 11:15:00", ArrivalDatetime = "2027-06-07 14:00:00" },
            new { PlaneId = 1, StartAirportId = 3, DestinationId = 5, Price = 70.00, DepartureDatetime = "2027-06-07 15:00:00", ArrivalDatetime = "2027-06-07 17:30:00" },
            new { PlaneId = 1, StartAirportId = 5, DestinationId = 3, Price = 70.00, DepartureDatetime = "2027-06-07 18:30:00", ArrivalDatetime = "2027-06-07 21:00:00" },
            new { PlaneId = 2, StartAirportId = 3, DestinationId = 6, Price = 140.00, DepartureDatetime = "2027-06-08 08:30:00", ArrivalDatetime = "2027-06-08 12:30:00" },
            new { PlaneId = 2, StartAirportId = 6, DestinationId = 3, Price = 140.00, DepartureDatetime = "2027-06-08 13:30:00", ArrivalDatetime = "2027-06-08 17:30:00" },
            new { PlaneId = 3, StartAirportId = 3, DestinationId = 7, Price = 35.00, DepartureDatetime = "2027-06-08 18:30:00", ArrivalDatetime = "2027-06-08 19:45:00" },
            new { PlaneId = 3, StartAirportId = 7, DestinationId = 3, Price = 35.00, DepartureDatetime = "2027-06-08 20:45:00", ArrivalDatetime = "2027-06-08 22:00:00" },

            // === MALAGA (4) ROUTES ===
            new { PlaneId = 4, StartAirportId = 4, DestinationId = 5, Price = 60.00, DepartureDatetime = "2027-06-09 09:00:00", ArrivalDatetime = "2027-06-09 11:15:00" },
            new { PlaneId = 4, StartAirportId = 5, DestinationId = 4, Price = 60.00, DepartureDatetime = "2027-06-09 12:15:00", ArrivalDatetime = "2027-06-09 14:30:00" },
            new { PlaneId = 1, StartAirportId = 4, DestinationId = 6, Price = 150.00, DepartureDatetime = "2027-06-09 15:30:00", ArrivalDatetime = "2027-06-09 20:00:00" },
            new { PlaneId = 1, StartAirportId = 6, DestinationId = 4, Price = 150.00, DepartureDatetime = "2027-06-09 21:00:00", ArrivalDatetime = "2027-06-09 23:30:00" },
            new { PlaneId = 2, StartAirportId = 4, DestinationId = 7, Price = 95.00, DepartureDatetime = "2027-06-10 10:00:00", ArrivalDatetime = "2027-06-10 12:15:00" },
            new { PlaneId = 2, StartAirportId = 7, DestinationId = 4, Price = 95.00, DepartureDatetime = "2027-06-10 13:15:00", ArrivalDatetime = "2027-06-10 15:30:00" },

            // === ROME (5) ROUTES ===
            new { PlaneId = 3, StartAirportId = 5, DestinationId = 6, Price = 90.00, DepartureDatetime = "2027-06-11 08:00:00", ArrivalDatetime = "2027-06-11 11:15:00" },
            new { PlaneId = 3, StartAirportId = 6, DestinationId = 5, Price = 90.00, DepartureDatetime = "2027-06-11 12:15:00", ArrivalDatetime = "2027-06-11 15:30:00" },
            new { PlaneId = 4, StartAirportId = 5, DestinationId = 7, Price = 80.00, DepartureDatetime = "2027-06-11 16:30:00", ArrivalDatetime = "2027-06-11 18:45:00" },
            new { PlaneId = 4, StartAirportId = 7, DestinationId = 5, Price = 80.00, DepartureDatetime = "2027-06-11 19:45:00", ArrivalDatetime = "2027-06-11 22:00:00" },

            // === ISTANBUL (6) & DUBLIN (7) CONNECTIONS ===
            new { PlaneId = 1, StartAirportId = 6, DestinationId = 7, Price = 160.00, DepartureDatetime = "2027-06-12 10:00:00", ArrivalDatetime = "2027-06-12 13:30:00" }, // Istanbul naar Dublin
            new { PlaneId = 1, StartAirportId = 7, DestinationId = 6, Price = 160.00, DepartureDatetime = "2027-06-12 14:30:00", ArrivalDatetime = "2027-06-12 20:00:00" }  // Dublin naar Istanbul
        };

         _connection.Execute(sql, Flights);
    }
    public List<FlightModel> GetAll()
    {
        // Get flight information including the departure airport.
        string sql = @"SELECT
                           id AS Id,
                           plane_id AS PlaneId,
                           start_airport_id AS StartAirportId,
                           destination_id AS DestinationId,
                           price AS Price,
                           arrival_datetime AS ArrivalDatetime,
                           departure_datetime AS DepartureDatetime
                       FROM Flight";

        return _connection.Query<FlightModel>(sql).ToList();
    }

    public List<FlightModel> Search(Int64 startAirportId, Int64 destinationId, string date)
    {
        string sql = "SELECT * FROM Flight WHERE start_airport_id = @StartAirportId AND destination_id = @DestinationId AND substr(departure_datetime, 1, 10) = @Date";

        return _connection.Query<FlightModel>(sql, new { StartAirportId = startAirportId, DestinationId = destinationId, Date = date }).AsList();
    }

    public FlightModel? GetById(Int64 id)
    {
        // Get a specific flight including the departure airport.
        string sql = @"SELECT
                           id AS Id,
                           plane_id AS PlaneId,
                           start_airport_id AS StartAirportId,
                           destination_id AS DestinationId,
                           price AS Price,
                           arrival_datetime AS ArrivalDatetime,
                           departure_datetime AS DepartureDatetime
                       FROM Flight
                       WHERE id = @Id";

        return _connection.QueryFirstOrDefault<FlightModel>(
            sql,
            new { Id = id }
        );
    }

    public List<FlightModel> GetFlightsByDepartureAirport(Int64 airportId)
    {
        string sql = @"SELECT
                        id AS Id,
                        plane_id AS PlaneId,
                        start_airport_id AS StartAirportId,
                        destination_id AS DestinationId,
                        price AS Price,
                        arrival_datetime AS ArrivalDatetime,
                        departure_datetime AS DepartureDatetime
                    FROM Flight
                    WHERE start_airport_id = @AirportId";

        return _connection.Query<FlightModel>(sql, new { AirportId = airportId }).ToList();
    }

    public void Update(FlightModel flight)
    {
        string sql = @"UPDATE Flight 
                    SET plane_id = @PlaneId, 
                        start_airport_id = @StartAirportId, 
                        destination_id = @DestinationId, 
                        price = @Price, 
                        arrival_datetime = @ArrivalDatetime, 
                        departure_datetime = @DepartureDatetime 
                    WHERE id = @Id";

        _connection.Execute(sql, flight);
    }
}