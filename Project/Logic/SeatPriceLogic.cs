public class SeatPriceLogic
{
    public bool HasTier(SeatModel[,] seatMap, SeatTier tier)
    {
        foreach (var seat in seatMap)
        {
            if (seat != null && seat.Tier == tier)
            {
                return true;
            }
        }

        return false;
    }

    public double GetTierPrice(SeatModel[,] seatMap, SeatTier tier)
    {
        foreach (var seat in seatMap)
        {
            if (seat != null && seat.Tier == tier)
            {
                return seat.Price;
            }
        }
        return 0;
    }
}
