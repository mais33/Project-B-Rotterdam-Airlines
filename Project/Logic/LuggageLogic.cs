public class LuggageLogic
{
    private readonly LuggageAccess _luggageAccess = new LuggageAccess();

    public bool IsValidBagCount(int bagCount)
    {
        return bagCount >= 0 && bagCount <= 10;
    }

    public bool IsValidWeight(int weight)
    {
        return weight >= 1 && weight <= 32;
    }

    public double CalculateBagPrice(int weight)
    {
        if (weight >= 1 && weight <= 10)
        {
            return 15.00;
        }
        else if (weight >= 11 && weight <= 20)
        {
            return 25.00;
        }
        else if (weight >= 21 && weight <= 32)
        {
            return 40.00;
        }

        return 0.00;
    }

    public double CalculateTotalLuggagePrice(List<LuggageModel> luggageList)
    {
        double total = 0.00;

        for (int i = 0; i < luggageList.Count; i++)
        {
            total += luggageList[i].Price;
        }

        return total;
    }

    public void SaveLuggageForReservation(Int64 reservationId, List<LuggageModel> luggageList)
    {
        if (luggageList == null || luggageList.Count == 0)
        {
            return;
        }

        Int64 ticketId = _luggageAccess.GetFirstTicketIdForReservation(reservationId);
        if (ticketId <= 0)
        {
            return;
        }

        for (int i = 0; i < luggageList.Count; i++)
        {
            luggageList[i].TicketId = ticketId;
            _luggageAccess.AddLuggage(luggageList[i]);
        }

        double luggageTotal = CalculateTotalLuggagePrice(luggageList);
        _luggageAccess.AddLuggagePriceToReservation(reservationId, luggageTotal);
    }

    public List<LuggageModel> GetLuggageForTicket(Int64 ticketId)
    {
        return _luggageAccess.GetByTicketId(ticketId);
    }
}
