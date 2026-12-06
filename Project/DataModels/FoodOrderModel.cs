public class FoodOrderModel
{
    public long Id { get; set; }
    public long TicketId { get; set; }
    public long FoodId { get; set; }
    public int Quantity { get; set; }

    public FoodOrderModel()
    {
    }

    public FoodOrderModel(long id, long ticketId,
        long foodId, int quantity)
    {
        Id = id;
        TicketId = ticketId;
        FoodId = foodId;
        Quantity = quantity;
    }
}