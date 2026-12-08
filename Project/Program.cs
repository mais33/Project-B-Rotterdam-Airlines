// See https://aka.ms/new-console-template for more information

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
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


    // run this code to seed the database. If you want to change data, you need to first delete the database an make a new database: (database.db)


    // accountsAccess.SeedAccounts();
    // airportAccess.SeedAirports();
    // foodAccess.SeedFood();
    // planeAccess.SeedPlanes();
    // flightAccess.SeedFlights(); 
}

CreateDatabase();
Menu.Start();

