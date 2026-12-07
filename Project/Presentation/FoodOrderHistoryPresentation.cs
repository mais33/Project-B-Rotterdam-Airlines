public static class FoodOrderHistoryPresentation
{
    private static readonly FoodOrderHistoryLogic _logic =
        new FoodOrderHistoryLogic();

    private static readonly FoodOrderPresentation _presentation =
        new FoodOrderPresentation();

    // Displays the saved food orders for a ticket.
    public static void ShowFoodOrders(long ticketId)
    {
        List<FoodOrderModel> orders =
            _logic.GetFoodOrdersByTicketId(ticketId);

        Console.WriteLine();
        Console.WriteLine("  PRE-ORDERED FOOD AND DRINKS");
        Console.WriteLine("  ------------------------------------");

        if (orders.Count == 0)
        {
            Console.WriteLine("  No food or drinks ordered.");
        }
        else
        {
            _presentation.ShowOrder(orders);
        }

        Console.WriteLine();
        Console.WriteLine("  ------------------------------------");
        Console.WriteLine();
    }
}