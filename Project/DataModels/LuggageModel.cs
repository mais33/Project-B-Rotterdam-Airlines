public class LuggageModel
{
    public Int64 Id { get; set; }
    public Int64 TicketId { get; set; }
    public int Weight { get; set; }
    public double Price { get; set; }

    public LuggageModel()
    {
    }

    public LuggageModel(Int64 id, Int64 ticketId, int weight, double price)
    {
        Id = id;
        TicketId = ticketId;
        Weight = weight;
        Price = price;
    }
}
