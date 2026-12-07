
using System.Globalization;

public class FlightLogic
{
    private FlightAccess _access = new();


    public List<FlightModel> GetFlights()
    {
        return _access.GetAll();
    }

    public FlightModel? GetFlightById(Int64 id)
    {
        return _access.GetById(id);
    }

    public List<FlightModel> GetFlightsByDepartureAirport(Int64 airportId)
    {
        return _access.GetFlightsByDepartureAirport(airportId);
    }

    public bool TryParseDate(string input, out DateTime date)
    {
        return DateLogic.TryReadDate(input, out date);
    }

    public bool IsDateInPast(DateTime date)
    {
        return date.Date < DateTime.Today;
    }

    public bool IsValidReturnDate(DateTime departureDate, DateTime returnDate)
    {
        return returnDate.Date >= departureDate.Date;
    }

    public List<FlightModel> SearchFlights(
     AirportModel start,
     AirportModel destination,
     DateTime date)
    {
        string searchDate = DateLogic.DateToText(date);

        return _access.Search(
            start.Id,
            destination.Id,
            searchDate
        );
    }

    // Get the date from the departure datetime.
    public string GetDate(string departure)
    {
        string[] parts = departure.Split(' ');
        return parts[0];
    }
    
    // The part after the space is the time.
    public string GetTime(string departure)
    {
        string[] parts = departure.Split(' ');

        if (parts.Length > 1)
        {
            return parts[1];
        }

        return "";
    }

    public void UpdateFlight(FlightModel flight)
    {
        _access.Update(flight); 
    }

    public bool IsValidFlightPrice(int? price)
    {
        if (price < 15)
        {
            return false; 
        }
        return true;
    }

    public bool UpdateDepartureAirport(AirportModel foundairport, FlightModel flight)
    {
        if (foundairport == null) return false;
        if (foundairport.Id == flight.DestinationId) return false;

        if (foundairport.Id != flight.StartAirportId)
        {
            flight.StartAirportId = foundairport.Id;
            return true;
        }

        return false;
    }

    public bool UpdateArrivalAirport(AirportModel foundAirport, FlightModel flight)
    {
        if (foundAirport == null) return false;
        if (foundAirport.Id == flight.StartAirportId) return false;

        if (foundAirport.Id != flight.DestinationId)
        {
            flight.DestinationId = foundAirport.Id;
            return true;
        }

        return false;
    }

    public OperationResult UpdateArrivalDateTime(FlightModel flight, string newDateTimeText)
    {
        if(flight is null) return OperationResult.FailureResult(" > Error: Flight data could not be loaded.");

        if (!DateLogic.TryReadDateTime(newDateTimeText, out DateTime newArrival))
        {
            return OperationResult.FailureResult(" > Invalid date format. Please use DD-MM-YYYY HH:mm.");
        }
        if (DateLogic.TryReadDateTime(flight.DepartureDatetime, out DateTime currentDeparture))
        {
            if (newArrival <= currentDeparture)
            {
                return OperationResult.FailureResult(" > The Arrival time cannot be before the Departure time");
            }
        }

        flight.ArrivalDatetime = newDateTimeText;
        return OperationResult.SuccessResult();
    }

    public OperationResult UpdateDepartureDateTime(FlightModel flight, string newDateTimeText)
    {
        if(flight is null) return OperationResult.FailureResult(" > Error: Flight data could not be loaded.");
        
        if (!DateLogic.TryReadDateTime(newDateTimeText, out DateTime newDeparture))
        {
            return OperationResult.FailureResult(" > Invalid date format. Please use DD-MM-YYYY HH:mm.");
        }
        if (DateLogic.TryReadDateTime(flight.ArrivalDatetime, out DateTime currentArrival))
        {
            if (newDeparture >= currentArrival)
            {
                return OperationResult.FailureResult(" > The Departure time cannot be after the arrival time");
            }
        }

        flight.DepartureDatetime = newDateTimeText;
        return OperationResult.SuccessResult();
    }

    public bool UpdateFlightPrice(FlightModel flight, int? newPrice)
    {
        if(flight != null && IsValidFlightPrice(newPrice))
        {
            flight.Price = newPrice.Value;
            return true;
        }

        return false;
    }

    public bool UpdateFlightPlane(FlightModel flight, PlaneModel foundPlane)
    {
        if (foundPlane != null)
        {
            flight.PlaneId = foundPlane.Id;
            return true;
        }

        return false;
    }
    

}
