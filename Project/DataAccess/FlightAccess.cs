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