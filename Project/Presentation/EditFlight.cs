using System.Data.Common;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

public class EditFlight
{
    private FlightLogic flightLogic = new();
    private AirportLogic airportLogic  = new();
    private PlaneLogic planeLogic = new();
    public void Start()
    {
        EditSelect();
    }

    private void FlightsOverview(List<FlightModel> flights)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("                EDIT FLIGHT OVERVIEW              ");
        Console.WriteLine("==================================================");
        Console.WriteLine();

        if (flights.Count == 0)
        {
            Console.WriteLine("  > No flights available at the moment.");
            Console.WriteLine();
        }
        else
        {
            for (int i = 0; i < flights.Count; i++)
            {
                FlightModel flight = flights[i];

                string departure = airportLogic.GetDepartureCity(flight);
                string destination = airportLogic.GetDestinationCity(flight);

                Console.WriteLine($"  [{i + 1}] {departure} -> {destination}");
                Console.WriteLine($"      Departure:  {flight.DepartureDatetime}");
                Console.WriteLine($"      Price:      EUR {flight.Price:0.00}");
                Console.WriteLine();
            }
        }

        Console.WriteLine("--------------------------------------------------");
    }

    public void EditSelect()
    {
        bool selecting = true;

        while (selecting)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("                  EDIT FLIGHTS                  ");
            Console.WriteLine("==================================================");
            Console.WriteLine();
            Console.WriteLine("  [1] Edit a Flight");
            Console.WriteLine("  [2] Return to Admin menu");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("  Choose an option (1-2): ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                List<FlightModel> flights = ChooseFlightsByStartAirport();
                FlightsOverview(flights);

                if (flights.Count > 0) AskEditFlight(flights);

                Console.WriteLine("  Press any key to return to the menu...");
                Console.ReadKey();
            }

            if (choice == "2")
            {
                Console.WriteLine("  > Returning to Admin menu");
                Console.WriteLine();
                Console.WriteLine("  > Press any key to return...");
                Console.ReadKey();
                selecting = false;
            }
        }
    }

    public List<FlightModel> ChooseFlightsByStartAirport()
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("                  AIRPORTS                        ");
        Console.WriteLine("==================================================");
        Console.WriteLine(AllAirportsOverview());
        Console.WriteLine("Please enter the starting airport to see available flights");

        string choice = Console.ReadLine() ?? "";
        List<FlightModel> allFlights = new();

        if(int.TryParse(choice, out int airportId))
        {
            allFlights = flightLogic.GetFlightsByDepartureAirport(airportId);
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("  > Invalid choice. Please choose a number from the list.");
            Console.WriteLine();
            Console.WriteLine("  Press any key to continue...");
            Console.ReadKey();
        }


        return allFlights;
    }

    

    public string AvailableAirports()
    {
        List<AirportModel> airports = airportLogic.GetAirports();
        string availableAirports = "";

        foreach(var airport in airports)
        {
            availableAirports += airport.City;
            availableAirports += " ";
        }

        return availableAirports;
    }

    public void AskEditFlight(List<FlightModel> flights)
    {
        bool entering = true;

        while(entering)
        {
            Console.WriteLine(" Enter the corresponding id to edit a flight");
            string idInput = Console.ReadLine() ?? "";

            if (int.TryParse(idInput, out int choice))
            {
                if(choice > 0)
                { 
                    FlightModel flight = flights[choice - 1];
                    PlaneModel plane = planeLogic.GetPlaneById(flight.PlaneId);
                    EditMenu(flight, plane);
                    entering = false;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("  > Invalid choice. Please choose a number from the list.");
                    Console.WriteLine();
                    Console.WriteLine("  Press any key to continue...");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("  > Please enter a valid number.");
                Console.WriteLine();
                Console.WriteLine("  Press any key to continue...");
                Console.ReadKey();
            }

        }
    }

    public void EditMenu(FlightModel flight, PlaneModel plane)
    {
        Console.Clear();

        bool selecting = true;
        if (flight is null || plane is null)
        {
            Console.WriteLine("  > Error: Flight data could not be loaded.");
            Console.ReadKey();
            return;
        }
        List<ActionMenu> menuOptions = new List<ActionMenu>
        {
            new ActionMenu("Plane", () => EditPlaneMenu(plane, flight)),
            new ActionMenu("Departure city", () => EditDeparturecity(flight)),
            new ActionMenu("Destination city", () => EditArrivalcity(flight)),
            new ActionMenu("Price", () => EditFlightPrice(flight)),
            new ActionMenu("Arrival date/time", () => EditArrivalDateTime(flight)),
            new ActionMenu("Departure date/time", () => EditDepartureDateTime(flight)),
            new ActionMenu("Return", () => selecting = false)
        };



        while (selecting)
        {
            PlaneModel currentPlane = planeLogic.GetPlaneById(flight.PlaneId);

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("                  EDIT FLIGHT DATA                ");
            Console.WriteLine("==================================================");
            Console.WriteLine();
            Console.WriteLine($"  [1] Plane: {currentPlane.Name}, {currentPlane.Model}");
            Console.WriteLine($"  [2] Departure city: {airportLogic.GetAirportById(flight.StartAirportId).City}");
            Console.WriteLine($"  [3] Destination city: {airportLogic.GetAirportById(flight.DestinationId).City}");
            Console.WriteLine($"  [4] Price: €{flight.Price:0.00}");
            Console.WriteLine($"  [5] Arrival date/time: {flight.ArrivalDatetime}");
            Console.WriteLine($"  [6] Departure date/time: {flight.DepartureDatetime}");
            Console.WriteLine($"  [7] Return");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("  Choose an option (1-7): ");

            string choice = Console.ReadLine() ?? "";

            if (int.TryParse(choice, out int index) && index > 0 && index <= menuOptions.Count)
            {
                menuOptions[index - 1].actionMenu();
            }
        }

    }
    
    public void EditPlaneMenu(PlaneModel plane, FlightModel flight)
    {
        Console.WriteLine($" Current Plane: {planeLogic.GetPlaneById(plane.Id).Name}, {planeLogic.GetPlaneById(plane.Id)?.Model}\n");

        List<ActionMenu> menuOptions = new List<ActionMenu>
        {
            new ActionMenu("Edit Plane", () => EditPlane(flight)),
            new ActionMenu("Return", () => Console.WriteLine("Returning"))
        };

        bool selecting = true;
        while(selecting)
        {  
            Console.Clear();
            PlaneModel currentPlane = planeLogic.GetPlaneById(flight.PlaneId);
            Console.WriteLine($"  Plane: {currentPlane.Name}, {currentPlane.Model}\n");

            Console.WriteLine("  [1] Edit Plane");
            Console.WriteLine("  [2] Return to Edit menu");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("  Choose an option (1-2): ");
        

            string choice = Console.ReadLine() ?? "";

            if (int.TryParse(choice, out int index) && index > 0 && index <= menuOptions.Count)
            {
                if (index == 2)
                {
                    selecting = false;
                }

                else
                {
                    menuOptions[index - 1].actionMenu();
                }
            }
            else
            {
                Console.WriteLine("\n  > Please enter a valid number (1-2).");
                Console.WriteLine("  Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    public void EditDepartureCityMenu(AirportModel airport, FlightModel flight)
    {
        Console.WriteLine($"  [2] Departure city: {airportLogic.GetAirportById(flight.StartAirportId).City}\n");

        List<ActionMenu> menuOptions = new List<ActionMenu>
        {
            new ActionMenu("Edit Departure city", () => EditDeparturecity(flight)),
            new ActionMenu("Return", () => Console.WriteLine("Returning"))
        };

        bool selecting = true;
        while(selecting)
        {  
            Console.Clear();
            AirportModel currentAirport = airportLogic.GetAirportById(flight.StartAirportId);
            Console.WriteLine($"  Airport: {currentAirport.City}\n");

            Console.WriteLine("  [1] Edit Departure city");
            Console.WriteLine("  [2] Return to Edit menu");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("  Choose an option (1-2): ");
        

            string choice = Console.ReadLine() ?? "";

            if (int.TryParse(choice, out int index) && index > 0 && index <= menuOptions.Count)
            {
                if (index == 2)
                {
                    selecting = false;
                }

                else
                {
                    menuOptions[index - 1].actionMenu();
                }
            }
            else
            {
                Console.WriteLine("\n  > Please enter a valid number (1-2).");
                Console.WriteLine("  Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    public string AllPlanesOverview()
    {
        string planesOverview = "";

        List<PlaneModel> planes = planeLogic.GetAllPlanes();
        foreach(var plane in planes)
        {
           planesOverview += $"  [{plane.Id}] {plane.Name} ({plane.Model})\n";
        }

        return planesOverview;
    }

    public string AllAirportsOverview()
    {
        string airportsOverview = "";

        List<AirportModel> airports = airportLogic.GetAirports();
        foreach(var airport in airports)
        {
           airportsOverview += $"  [{airport.Id}] {airport.City} ({airport.Name})\n";
        }

        return airportsOverview;
    }
    

    public int? AskEditPrompt(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            ConsoleKeyInfo action = Console.ReadKey(true);
            
            if (action.Key == ConsoleKey.Escape)
            {
                return null; 
            }

            Console.Write(action.KeyChar); // without this line, first typed character will not show in terminal
            string input = action.KeyChar + (Console.ReadLine() ?? ""); //add first key and rest of the input

            if (int.TryParse(input, out int result))
            {
                return result;
            }

            Console.WriteLine("\n  > Invalid input. Please enter a valid number.");
        }
    }

    public int? AskPricePrompt(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            ConsoleKeyInfo action = Console.ReadKey(true);
            
            if (action.Key == ConsoleKey.Escape)
            {
                return null; 
            }

            Console.Write(action.KeyChar); // without this line, first typed character will not show in terminal
            string input = action.KeyChar + (Console.ReadLine() ?? ""); //add first key and rest of the input

            if (int.TryParse(input, out int result))
            {
                if(IsValidFlightPrice(result))
                {
                    return result;
                }
                
                continue;
            }

            Console.WriteLine("\n  > Invalid input. Please enter a valid number.");
        }
    }

    public string? AskDateTimePrompt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            ConsoleKeyInfo action = Console.ReadKey(true);
            
            if (action.Key == ConsoleKey.Escape)
            {
                return null; 
            }

            Console.Write(action.KeyChar); // without this line, first typed character will not show in terminal
            string input = action.KeyChar + (Console.ReadLine() ?? ""); //add first key and rest of the input

            if(DateLogic.TryReadDateTime(input, out DateTime validDateTime))
            {
                return DateLogic.DateTimeToText(validDateTime);
            }
            

            Console.WriteLine("\n  > Invalid input. Please enter a valid date/time.");
        }
    }


    public void EditPlane(FlightModel flight)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("                    EDIT PLANE                    ");
        Console.WriteLine("==================================================");
        Console.WriteLine(AllPlanesOverview());
        Console.WriteLine("--------------------------------------------------");
        
        int? Id = AskEditPrompt(" Enter the ID of the new plane (or press Escape to return): ");
        if (Id == null) return;

        PlaneModel foundPlane = planeLogic.GetPlaneById(Id.Value); // .Value converts the ?int to int

        if (flightLogic.UpdateFlightPlane(flight, foundPlane))
        {
            flightLogic.UpdateFlight(flight);
            Console.WriteLine($"\n  > Successfully changed plane to {foundPlane.Name}!");
        }
        else
        {
            Console.WriteLine("\n  > Plane ID not found. No changes made.");
        }

        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();
    }

    public void EditDeparturecity(FlightModel flight)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("               EDIT DEPARTURE CITY                ");
        Console.WriteLine("==================================================");
        Console.WriteLine(AllAirportsOverview());
        Console.WriteLine("--------------------------------------------------");

        int? Id = AskEditPrompt(" Enter the ID of the new departure city: (or press escape to return)");
        if (Id == null) return;

        AirportModel foundAirport = airportLogic.GetAirportById(Id.Value);
        if(foundAirport.Id == flight.DestinationId)
        {
            Console.WriteLine("\n  > Departure city cannot be the same as the destination airport.");
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey();
            return;
        }
        if (flightLogic.UpdateDepartureAirport(foundAirport, flight))
        {
            flightLogic.UpdateFlight(flight);
            Console.WriteLine($"\n  > Successfully changed departure city to {foundAirport.City}!");
        }
        else
        {
            Console.WriteLine("\n  > Airport ID not found. No changes made.");
        }

        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();    
    }

    public void EditArrivalcity(FlightModel flight)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("                EDIT ARRIVAL CITY                 ");
        Console.WriteLine("==================================================");
        Console.WriteLine(AllAirportsOverview());
        Console.WriteLine("--------------------------------------------------");

        int? Id = AskEditPrompt(" Enter the ID of the new arrival city: (or press escape to return)");
        if (Id == null) return;

        AirportModel foundAirport = airportLogic.GetAirportById(Id.Value);

        if(foundAirport.Id == flight.StartAirportId)
        {
            Console.WriteLine("\n  > Arrival city cannot be the same as the starting airport.");
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey();
            return;
        }
        if (flightLogic.UpdateArrivalAirport(foundAirport,flight))
        {
            flightLogic.UpdateFlight(flight);
            Console.WriteLine($"\n  > Successfully changed arrival city to {foundAirport.City}!");
        }
        else
        {
            Console.WriteLine("\n  > Airport ID not found. No changes made.");
        }

        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();
    }

    public void EditFlightPrice(FlightModel flight)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("                    EDIT PRICE                    ");
        Console.WriteLine("==================================================");   
        Console.WriteLine($" Current flight price: €{flight.Price}");
        Console.WriteLine("--------------------------------------------------");

        int? newPrice = AskPricePrompt("  Enter a new price for this flight: (or press escape to return) ");
        if (newPrice is null) return;

        if(flightLogic.UpdateFlightPrice(flight, newPrice))
        {
            flightLogic.UpdateFlight(flight);
            Console.WriteLine($"\n  > Successfully changed flight price to €{flight.Price}!");   
        }

        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();   
    }

    public void EditArrivalDateTime(FlightModel flight)
    {
        while(true)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("              EDIT ARRIVAL DATE/TIME              ");
            Console.WriteLine("==================================================");    
            Console.WriteLine($" Current arrival date/time: {flight.ArrivalDatetime}");
            Console.WriteLine($" Current Departure date/time: {flight.DepartureDatetime}");
            Console.WriteLine("--------------------------------------------------");

            string? newDateTime = AskDateTimePrompt("  Enter a new Arrival date/time (dd-mm-yyyy hh:mm) for this flight: (or press escape to return) ");
            if (newDateTime is null) return;
            OperationResult result = flightLogic.UpdateArrivalDateTime(flight, newDateTime);

            if(result.Success)
            {   
                flightLogic.UpdateFlight(flight);
                Console.WriteLine($"\n  > Successfully changed arrival date/time to {flight.ArrivalDatetime}!");
                Console.WriteLine("\n  Press any key to continue...");
                Console.ReadKey();
                return;
            }
            else
            {
                Console.WriteLine($"\n{result.FailureMessage}");
                Console.WriteLine("\n  Press any key to try again...");
                Console.ReadKey();
            }
        }
    }

    public void EditDepartureDateTime(FlightModel flight)
    {
        while(true)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("             EDIT DEPARTURE DATE/TIME             ");
            Console.WriteLine("==================================================");   
            Console.WriteLine($" Current Departure date/time: {flight.DepartureDatetime}");
            Console.WriteLine($" Current arrival date/time: {flight.ArrivalDatetime}");
            Console.WriteLine("--------------------------------------------------");

            string? newDateTime = AskDateTimePrompt("  Enter a new Departure date/time (dd-mm-yyyy hh:mm) for this flight: (or press escape to return) ");
            if (newDateTime is null) return;

            OperationResult result = flightLogic.UpdateDepartureDateTime(flight, newDateTime);

            if(result.Success)
            {
                flightLogic.UpdateFlight(flight);
                Console.WriteLine($"\n  > Successfully changed arrival date/time to {flight.ArrivalDatetime}!");
                Console.WriteLine("\n  Press any key to continue...");
                Console.ReadKey();
                return;
            }
            else
            {
                Console.WriteLine($"\n{result.FailureMessage}");
                Console.WriteLine("\n  Press any key to try again...");
                Console.ReadKey();
            }

        }
    }

    public bool IsValidFlightPrice(int? price)
    {
        if(!flightLogic.IsValidFlightPrice(price))
        {
            Console.WriteLine("\n  > The price for a flight cannot be below €15,00");
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey();
            return false; 
        }

        return true;
    }
}