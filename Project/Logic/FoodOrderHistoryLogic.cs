public class FoodOrderHistoryLogic
{
    private readonly FoodOrderAccess _foodOrderAccess =
        new FoodOrderAccess();

    // Retrieves the saved food orders for a valid ticket.
    public List<FoodOrderModel> GetFoodOrdersByTicketId(
        long ticketId)
    {
        if (ticketId <= 0)
        {
            throw new ArgumentException("Invalid ticket ID.");
        }

        return _foodOrderAccess.GetFoodOrdersByTicketId(
            ticketId);
    }
}