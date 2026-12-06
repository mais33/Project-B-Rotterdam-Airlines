
public class FoodOrderLogic
{
    private readonly FoodAccess _foodAccess = new FoodAccess();

    // Retrieves food items from the selected category.
    public List<FoodModel> GetFoodByCategory(string category)
    {
        if (!IsValidCategory(category))
        {
            throw new ArgumentException("Invalid food category.");
        }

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

    // Checks whether a food item and quantity are valid.
    public void ValidateFoodOrder(FoodModel food, int quantity)
    {
        if (food == null || food.Id <= 0)
        {
            throw new ArgumentException("Invalid food item.");
        }

        if (!IsValidCategory(food.Category))
        {
            throw new ArgumentException("Invalid food category.");
        }

        CalculateItemTotal(food.Price, quantity);
    }

    // Finds an existing item in the order.
    public FoodOrderModel? FindOrderItem(
        List<FoodOrderModel> orders, long foodId)
    {
        return orders.FirstOrDefault(
            order => order.FoodId == foodId);
    }

    // Adds a food item or increases its existing quantity.
    public void AddItem(
        List<FoodOrderModel> orders,
        FoodModel food,
        int quantity)
    {
        ValidateFoodOrder(food, quantity);

        FoodOrderModel? existingOrder =
            FindOrderItem(orders, food.Id);

        if (existingOrder != null)
        {
            int newQuantity =
                checked(existingOrder.Quantity + quantity);

            UpdateQuantity(orders, food.Id, newQuantity);
            return;
        }

        orders.Add(new FoodOrderModel(
            0, 0, food.Id, quantity));
    }

    // Changes the quantity of an existing order item.
    public void UpdateQuantity(
        List<FoodOrderModel> orders,
        long foodId,
        int quantity)
    {
        if (!IsValidQuantity(quantity))
        {
            throw new ArgumentException("Invalid quantity.");
        }

        FoodOrderModel order =
            GetRequiredOrderItem(orders, foodId);

        order.Quantity = quantity;
    }

    // Removes an existing food item from the order.
    public void RemoveItem(
        List<FoodOrderModel> orders, long foodId)
    {
        FoodOrderModel order =
            GetRequiredOrderItem(orders, foodId);

        orders.Remove(order);
    }

    // Retrieves an order item or reports that it does not exist.
    private FoodOrderModel GetRequiredOrderItem(
        List<FoodOrderModel> orders, long foodId)
    {
        FoodOrderModel? order =
            FindOrderItem(orders, foodId);

        if (order == null)
        {
            throw new ArgumentException(
                "Item not found in the order.");
        }

        return order;
    }

    // Calculates the total price of all selected items.
    public double CalculateOrderTotal(
        List<FoodOrderModel> orders,
        List<FoodModel> foods)
    {
        double total = 0;

        foreach (FoodOrderModel order in orders)
        {
            FoodModel? food =
                GetFoodById(foods, order.FoodId);

            if (food == null)
            {
                throw new ArgumentException(
                    "Food item not found.");
            }

            ValidateFoodOrder(food, order.Quantity);

            total += CalculateItemTotal(
                food.Price, order.Quantity);
        }

        if (!double.IsFinite(total))
        {
            throw new ArgumentException("Invalid order total.");
        }

        return total;
    }
}
