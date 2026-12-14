using Microsoft.Data.Sqlite;
using Dapper;

public class FlightAccess : IDataAccess<FlightModel>
{
    private SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/database.db");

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

    public void Write(FlightModel flight)
    {
        string sql = @"INSERT INTO Flight 
                        (plane_id, start_airport_id, destination_id, price, arrival_datetime, departure_datetime) 
                       VALUES 
                        (@PlaneId, @StartAirportId, @DestinationId, @Price, @ArrivalDatetime, @DepartureDatetime);";

        _connection.Execute(sql, flight);
    }
}