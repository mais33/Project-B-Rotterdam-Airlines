
public class FoodOrderLogic
{
    private readonly FoodAccess _foodAccess = new FoodAccess();

    // Retrieves all food and drink items.
    public List<FoodModel> GetAllFood()
    {
        return _foodAccess.GetAllFood();
    }

    // Retrieves food items from the selected category.
    public List<FoodModel> GetFoodByCategory(string category)
    {
        if (!IsValidCategory(category))
        {
            throw new ArgumentException("Invalid food category.");
        }

        return GetAllFood()
            .Where(food => food.Category == category)
            .ToList();
    }

    // Checks whether the selected category is valid.
    public bool IsValidCategory(string category)
    {
        return category == "Snacks" || category == "Drinks";
    }

    // Finds a food item by its ID.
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

    // Validates a food item and calculates its total price.
    private double CalculateValidatedItemTotal(
        FoodModel food, int quantity)
    {
        if (food == null || food.Id <= 0)
        {
            throw new ArgumentException("Invalid food item.");
        }

        if (!IsValidCategory(food.Category))
        {
            throw new ArgumentException("Invalid food category.");
        }

        return CalculateItemTotal(food.Price, quantity);
    }

    // Checks whether a food item and quantity are valid.
    public void ValidateFoodOrder(FoodModel food, int quantity)
    {
        CalculateValidatedItemTotal(food, quantity);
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

            ValidateFoodOrder(food, newQuantity);

            existingOrder.Quantity = newQuantity;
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

    // Validates the structure of a passenger's food order.
    private void ValidateOrderItems(
        List<FoodOrderModel> orders)
    {
        if (orders == null)
        {
            throw new ArgumentException("Invalid food order.");
        }

        if (orders.Any(order => order == null))
        {
            throw new ArgumentException("Invalid order item.");
        }

        if (orders.Select(order => order.FoodId)
            .Distinct().Count() != orders.Count)
        {
            throw new ArgumentException(
                "Duplicate food items are not allowed.");
        }
    }

    // Validates selected items and calculates the order total.
    public double CalculateOrderTotal(
        List<FoodOrderModel> orders,
        List<FoodModel> foods)
    {
        ValidateOrderItems(orders);

        if (foods == null)
        {
            throw new ArgumentException("Invalid food catalog.");
        }

        double total = 0;

        foreach (FoodOrderModel order in orders)
        {
            FoodModel? food =
                GetFoodById(foods, order.FoodId);

            if (food == null)
            {
                throw new ArgumentException(
                    "Food item does not exist.");
            }

            total += CalculateValidatedItemTotal(
                food, order.Quantity);
        }

        if (!double.IsFinite(total))
        {
            throw new ArgumentException("Invalid order total.");
        }

        return total;
    }

    // Calculates the total price for one passenger.
    public double CalculateOrderTotal(
        List<FoodOrderModel> orders)
    {
        return CalculateOrderTotal(orders, GetAllFood());
    }

    // Validates all selected items for one passenger.
    public void ValidateOrder(
        List<FoodOrderModel> orders,
        List<FoodModel> foods)
    {
        CalculateOrderTotal(orders, foods);
    }

    // Checks whether order lists match the passenger count.
    private void ValidatePassengerOrderCount(
        List<List<FoodOrderModel>>? passengerOrders,
        int passengerCount)
    {
        if (passengerCount <= 0)
        {
            throw new ArgumentException(
                "Invalid passenger count.");
        }

        if (passengerOrders != null &&
            passengerOrders.Count != passengerCount)
        {
            throw new ArgumentException(
                "Food orders must match the number of passengers.");
        }
    }

    // Calculates food costs for one flight using the given catalog.
    public double CalculateFlightFoodTotal(
        List<List<FoodOrderModel>>? passengerOrders,
        List<FoodModel> foods)
    {
        if (passengerOrders == null)
        {
            return 0;
        }

        double total = passengerOrders.Sum(
            orders => CalculateOrderTotal(orders, foods));

        if (!double.IsFinite(total))
        {
            throw new ArgumentException("Invalid food total.");
        }

        return total;
    }

    // Calculates food costs for one flight.
    public double CalculateFlightFoodTotal(
        List<List<FoodOrderModel>>? passengerOrders)
    {
        if (passengerOrders == null)
        {
            return 0;
        }

        return CalculateFlightFoodTotal(
            passengerOrders, GetAllFood());
    }

    // Validates all passenger orders for one flight.
    public void ValidatePassengerOrders(
        List<List<FoodOrderModel>>? passengerOrders,
        int passengerCount,
        List<FoodModel> foods)
    {
        ValidatePassengerOrderCount(
            passengerOrders, passengerCount);

        CalculateFlightFoodTotal(passengerOrders, foods);
    }

    // Validates the relationship between orders and flights.
    private void ValidateFoodOrderStructure(
        List<List<FoodOrderModel>>? outboundFoodOrders,
        List<List<FoodOrderModel>>? returnFoodOrders,
        int passengerCount,
        bool hasReturnFlight)
    {
        if (!hasReturnFlight && returnFoodOrders != null)
        {
            throw new ArgumentException(
                "Return food orders require a return flight.");
        }

        ValidatePassengerOrderCount(
            outboundFoodOrders, passengerCount);

        ValidatePassengerOrderCount(
            returnFoodOrders, passengerCount);
    }

    // Validates and calculates both flight totals using one catalog.
    public (double OutboundTotal, double ReturnTotal)
        CalculateReservationFoodTotals(
            List<List<FoodOrderModel>>? outboundFoodOrders,
            List<List<FoodOrderModel>>? returnFoodOrders,
            int passengerCount,
            bool hasReturnFlight,
            List<FoodModel> foods)
    {
        ValidateFoodOrderStructure(
            outboundFoodOrders,
            returnFoodOrders,
            passengerCount,
            hasReturnFlight);

        double outboundTotal = CalculateFlightFoodTotal(
            outboundFoodOrders, foods);

        double returnTotal = CalculateFlightFoodTotal(
            returnFoodOrders, foods);

        if (!double.IsFinite(outboundTotal + returnTotal))
        {
            throw new ArgumentException(
                "Invalid reservation food total.");
        }

        return (outboundTotal, returnTotal);
    }

    // Retrieves the catalog once and calculates both flight totals.
    public (double OutboundTotal, double ReturnTotal)
        CalculateReservationFoodTotals(
            List<List<FoodOrderModel>>? outboundFoodOrders,
            List<List<FoodOrderModel>>? returnFoodOrders,
            int passengerCount,
            bool hasReturnFlight)
    {
        List<FoodModel> foods = new();

        if (outboundFoodOrders != null ||
            returnFoodOrders != null)
        {
            foods = GetAllFood();
        }

        return CalculateReservationFoodTotals(
            outboundFoodOrders,
            returnFoodOrders,
            passengerCount,
            hasReturnFlight,
            foods);
    }

    // Validates all food orders before reservation confirmation.
    public void ValidateReservationFoodOrders(
        List<List<FoodOrderModel>>? outboundFoodOrders,
        List<List<FoodOrderModel>>? returnFoodOrders,
        int passengerCount,
        bool hasReturnFlight)
    {
        CalculateReservationFoodTotals(
            outboundFoodOrders,
            returnFoodOrders,
            passengerCount,
            hasReturnFlight);
    }
}
