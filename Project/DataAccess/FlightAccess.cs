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
        int flightCount = _connection.ExecuteScalar<int>("SELECT COUNT(1) FROM Flight;");

        if (flightCount == 0)
        {
            string sql = @"
                INSERT INTO Flight (plane_id, destination_id, start_airport_id, price, arrival_datetime, departure_datetime) 
                VALUES (@PlaneId, @DestinationId, @StartAirportId, @Price, @ArrivalDatetime, @DepartureDatetime);";

            var Flights = new[]
            {
                // === ROTTERDAM (1) HUB ===
                new { PlaneId = 1, StartAirportId = 1, DestinationId = 2, Price = 69.99, DepartureDatetime = "01-06-2027 07:00", ArrivalDatetime = "01-06-2027 09:15" },
                new { PlaneId = 1, StartAirportId = 2, DestinationId = 1, Price = 74.99, DepartureDatetime = "01-06-2027 10:15", ArrivalDatetime = "01-06-2027 12:30" },
                new { PlaneId = 2, StartAirportId = 1, DestinationId = 3, Price = 49.99, DepartureDatetime = "01-06-2027 08:00", ArrivalDatetime = "01-06-2027 08:15" },
                new { PlaneId = 2, StartAirportId = 3, DestinationId = 1, Price = 54.99, DepartureDatetime = "01-06-2027 09:15", ArrivalDatetime = "01-06-2027 11:30" },
                new { PlaneId = 3, StartAirportId = 1, DestinationId = 4, Price = 89.99, DepartureDatetime = "01-06-2027 13:00", ArrivalDatetime = "01-06-2027 15:50" },
                new { PlaneId = 3, StartAirportId = 4, DestinationId = 1, Price = 89.99, DepartureDatetime = "01-06-2027 16:50", ArrivalDatetime = "01-06-2027 19:40" },
                new { PlaneId = 4, StartAirportId = 1, DestinationId = 5, Price = 79.50, DepartureDatetime = "02-06-2027 09:00", ArrivalDatetime = "02-06-2027 11:15" },
                new { PlaneId = 4, StartAirportId = 5, DestinationId = 1, Price = 79.50, DepartureDatetime = "02-06-2027 12:15", ArrivalDatetime = "02-06-2027 14:30" },
                new { PlaneId = 1, StartAirportId = 1, DestinationId = 6, Price = 129.99, DepartureDatetime = "02-06-2027 15:30", ArrivalDatetime = "02-06-2027 20:00" },
                new { PlaneId = 1, StartAirportId = 6, DestinationId = 1, Price = 134.99, DepartureDatetime = "02-06-2027 21:00", ArrivalDatetime = "02-06-2027 23:30" },
                new { PlaneId = 2, StartAirportId = 1, DestinationId = 7, Price = 59.99, DepartureDatetime = "03-06-2027 10:00", ArrivalDatetime = "03-06-2027 10:40" },
                new { PlaneId = 2, StartAirportId = 7, DestinationId = 1, Price = 59.99, DepartureDatetime = "03-06-2027 11:40", ArrivalDatetime = "03-06-2027 14:20" },

                // === BARCELONA (2) ROUTES ===
                new { PlaneId = 3, StartAirportId = 2, DestinationId = 3, Price = 65.00, DepartureDatetime = "04-06-2027 08:00", ArrivalDatetime = "04-06-2027 09:15" },
                new { PlaneId = 3, StartAirportId = 3, DestinationId = 2, Price = 65.00, DepartureDatetime = "04-06-2027 10:15", ArrivalDatetime = "04-06-2027 13:30" },
                new { PlaneId = 4, StartAirportId = 2, DestinationId = 4, Price = 45.00, DepartureDatetime = "04-06-2027 14:30", ArrivalDatetime = "04-06-2027 16:00" },
                new { PlaneId = 4, StartAirportId = 4, DestinationId = 2, Price = 45.00, DepartureDatetime = "04-06-2027 17:00", ArrivalDatetime = "04-06-2027 18:30" },
                new { PlaneId = 1, StartAirportId = 2, DestinationId = 5, Price = 55.00, DepartureDatetime = "05-06-2027 09:00", ArrivalDatetime = "05-06-2027 10:45" },
                new { PlaneId = 1, StartAirportId = 5, DestinationId = 2, Price = 55.00, DepartureDatetime = "05-06-2027 11:45", ArrivalDatetime = "05-06-2027 13:30" },
                new { PlaneId = 2, StartAirportId = 2, DestinationId = 6, Price = 110.00, DepartureDatetime = "05-06-2027 14:30", ArrivalDatetime = "05-06-2027 18:00" },
                new { PlaneId = 2, StartAirportId = 6, DestinationId = 2, Price = 110.00, DepartureDatetime = "05-06-2027 19:00", ArrivalDatetime = "05-06-2027 22:30" },
                new { PlaneId = 3, StartAirportId = 2, DestinationId = 7, Price = 75.00, DepartureDatetime = "06-06-2027 11:00", ArrivalDatetime = "06-06-2027 12:45" },
                new { PlaneId = 3, StartAirportId = 7, DestinationId = 2, Price = 75.00, DepartureDatetime = "06-06-2027 13:45", ArrivalDatetime = "06-06-2027 17:30" },

                // === LONDON (3) ROUTES ===
                new { PlaneId = 4, StartAirportId = 3, DestinationId = 4, Price = 85.00, DepartureDatetime = "07-06-2027 07:30", ArrivalDatetime = "07-06-2027 10:15" },
                new { PlaneId = 4, StartAirportId = 4, DestinationId = 3, Price = 85.00, DepartureDatetime = "07-06-2027 11:15", ArrivalDatetime = "07-06-2027 14:00" },
                new { PlaneId = 1, StartAirportId = 3, DestinationId = 5, Price = 70.00, DepartureDatetime = "07-06-2027 15:00", ArrivalDatetime = "07-06-2027 17:30" },
                new { PlaneId = 1, StartAirportId = 5, DestinationId = 3, Price = 70.00, DepartureDatetime = "07-06-2027 18:30", ArrivalDatetime = "07-06-2027 21:00" },
                new { PlaneId = 2, StartAirportId = 3, DestinationId = 6, Price = 140.00, DepartureDatetime = "08-06-2027 08:30", ArrivalDatetime = "08-06-2027 12:30" },
                new { PlaneId = 2, StartAirportId = 6, DestinationId = 3, Price = 140.00, DepartureDatetime = "08-06-2027 13:30", ArrivalDatetime = "08-06-2027 17:30" },
                new { PlaneId = 3, StartAirportId = 3, DestinationId = 7, Price = 35.00, DepartureDatetime = "08-06-2027 18:30", ArrivalDatetime = "08-06-2027 19:45" },
                new { PlaneId = 3, StartAirportId = 7, DestinationId = 3, Price = 35.00, DepartureDatetime = "08-06-2027 20:45", ArrivalDatetime = "08-06-2027 22:00" },

                // === MALAGA (4) ROUTES ===
                new { PlaneId = 4, StartAirportId = 4, DestinationId = 5, Price = 60.00, DepartureDatetime = "09-06-2027 09:00", ArrivalDatetime = "09-06-2027 11:15" },
                new { PlaneId = 4, StartAirportId = 5, DestinationId = 4, Price = 60.00, DepartureDatetime = "09-06-2027 12:15", ArrivalDatetime = "09-06-2027 14:30" },
                new { PlaneId = 1, StartAirportId = 4, DestinationId = 6, Price = 150.00, DepartureDatetime = "09-06-2027 15:30", ArrivalDatetime = "09-06-2027 20:00" },
                new { PlaneId = 1, StartAirportId = 6, DestinationId = 4, Price = 150.00, DepartureDatetime = "09-06-2027 21:00", ArrivalDatetime = "09-06-2027 23:30" },
                new { PlaneId = 2, StartAirportId = 4, DestinationId = 7, Price = 95.00, DepartureDatetime = "10-06-2027 10:00", ArrivalDatetime = "10-06-2027 12:15" },
                new { PlaneId = 2, StartAirportId = 7, DestinationId = 4, Price = 95.00, DepartureDatetime = "10-06-2027 13:15", ArrivalDatetime = "10-06-2027 15:30" },

                // === ROME (5) ROUTES ===
                new { PlaneId = 3, StartAirportId = 5, DestinationId = 6, Price = 90.00, DepartureDatetime = "11-06-2027 08:00", ArrivalDatetime = "11-06-2027 11:15" },
                new { PlaneId = 3, StartAirportId = 6, DestinationId = 5, Price = 90.00, DepartureDatetime = "11-06-2027 12:15", ArrivalDatetime = "11-06-2027 15:30" },
                new { PlaneId = 4, StartAirportId = 5, DestinationId = 7, Price = 80.00, DepartureDatetime = "11-06-2027 16:30", ArrivalDatetime = "11-06-2027 18:45" },
                new { PlaneId = 4, StartAirportId = 7, DestinationId = 5, Price = 80.00, DepartureDatetime = "11-06-2027 19:45", ArrivalDatetime = "11-06-2027 22:00" },

                // === ISTANBUL (6) & DUBLIN (7) CONNECTIONS ===
                new { PlaneId = 1, StartAirportId = 6, DestinationId = 7, Price = 160.00, DepartureDatetime = "12-06-2027 10:00", ArrivalDatetime = "12-06-2027 13:30" }, // Istanbul naar Dublin
                new { PlaneId = 1, StartAirportId = 7, DestinationId = 6, Price = 160.00, DepartureDatetime = "12-06-2027 14:30", ArrivalDatetime = "12-06-2027 20:00" }  // Dublin naar Istanbul
            };
        
            _connection.Execute(sql, Flights);
        }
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