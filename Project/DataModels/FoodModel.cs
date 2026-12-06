public class FoodModel
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public double Price { get; set; }

    public FoodModel()
    {
    }

    public FoodModel(long id, string name,
        string category, double price)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
    }
}