
public class FoodOrderLogic
{
    private readonly FoodAccess _foodAccess = new FoodAccess();

    // Retrieves food items from the selected category.
    public List<FoodModel> GetFoodByCategory(string category)
    {
        return _foodAccess.GetAllFood()
            .Where(food => food.Category == category)
            .ToList();
    }

    // Checks whether the selected category is valid.
    public bool IsValidCategory(string category)
    {
        return category == "Snacks" || category == "Drinks";
    }

    // Finds the selected food item.
    public FoodModel? GetFoodById(
        List<FoodModel> foods, long foodId)
    {
        return foods.FirstOrDefault(food => food.Id == foodId);
    }

    // Checks whether the quantity is valid.
    public bool IsValidQuantity(int quantity)
    {
        return quantity > 0;
    }

    // Checks whether the food price is valid.
    public bool IsValidPrice(double price)
    {
        return double.IsFinite(price) && price > 0;
    }

    // Calculates the price of an item and its quantity.
    public double CalculateItemTotal(double price, int quantity)
    {
        if (!IsValidPrice(price))
        {
            throw new ArgumentException("Invalid food price.");
        }

        if (!IsValidQuantity(quantity))
        {
            throw new ArgumentException("Invalid quantity.");
        }

        double total = price * quantity;

        if (!double.IsFinite(total))
        {
            throw new ArgumentException("Invalid total price.");
        }

        return total;
    }
}
