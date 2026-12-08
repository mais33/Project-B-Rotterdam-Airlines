using System;
using System.IO;
public class Program
{
    public static void Main(string[] args)
    {
        // Dit zorgt ervoor dat Dapper goed omgaat met underscores in SQLite kolommen
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

        CreateDatabase();
        SeatLogic seatLogic = new SeatLogic();
        seatLogic.SeedDatabaseSeats();
        Menu.Start();
    }

    static void CreateDatabase()
    {
        AccountsAccess accountsAccess = new();
        AirportAccess airportAccess = new();
        FlightAccess flightAccess = new();
        FoodAccess foodAccess = new();
        FoodOrderAccess foodOrderAccess = new();
        LuggageAccess luggageAccess = new();
        PassengerAccess passengerAccess = new();
        PlaneAccess planeAccess = new();
        TicketAccess ticketAccess = new();
        ReservationAccess reservationAccess = new();
        SeatAccess seatAccess = new();

        accountsAccess.CreateTable();
        airportAccess.CreateTable();
        flightAccess.CreateTable();
        foodAccess.CreateTable();
        foodOrderAccess.CreateTable();
        luggageAccess.CreateTable();
        passengerAccess.CreateTable();
        planeAccess.CreateTable();
        seatAccess.CreateTable();
        ticketAccess.CreateTable();
        reservationAccess.CreateTable();

        accountsAccess.SeedAccounts();
        airportAccess.SeedAirports();
        foodAccess.SeedFood();
        planeAccess.SeedPlanes();
        flightAccess.SeedFlights(); 
    }
}
