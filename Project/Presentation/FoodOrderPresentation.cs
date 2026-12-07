
public class FoodOrderPresentation
{
    private readonly FoodOrderLogic _foodLogic =
        new FoodOrderLogic();

    private readonly string[] _menuOptions =
    {
        "Snacks",
        "Drinks",
        "View order",
        "Edit order",
        "Remove item"
    };

    // Starts food ordering for one passenger and flight.
    public List<FoodOrderModel> Start()
    {
        List<FoodOrderModel> orders = new();

        if (!AskForFoodOrder())
        {
            return orders;
        }

        ShowOrderMenu(orders);

        return orders;
    }

    // Reopens the food menu using the existing order.
    public void EditExistingOrder(
        List<FoodOrderModel> orders)
    {
        ShowOrder(orders);
        ShowOrderMenu(orders);
    }

    // Asks whether the customer wants to order.
    private bool AskForFoodOrder()
    {
        while (true)
        {
            Console.WriteLine(
                "\nWould you like to order snacks or drinks?");

            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");

            Console.Write("Enter your choice: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return true;

                case "2":
                case null:
                    return false;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    // Displays the main food ordering menu.
    private void DisplayMenu()
    {
        Console.WriteLine("\n====== FOOD & DRINKS ======");

        for (int i = 0; i < _menuOptions.Length; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_menuOptions[i]}");
        }

        Console.WriteLine("0. Continue reservation");
        Console.Write("Enter your choice: ");
    }

    // Handles the selected menu option.
    private void ShowOrderMenu(
        List<FoodOrderModel> orders)
    {
        while (true)
        {
            DisplayMenu();

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowCategory("Snacks", orders);
                        break;

                    case "2":
                        ShowCategory("Drinks", orders);
                        break;

                    case "3":
                        ShowOrder(orders);
                        break;

                    case "4":
                        EditOrder(orders);
                        break;

                    case "5":
                        RemoveOrder(orders);
                        break;

                    case "0":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("The quantity is too large.");
            }
        }
    }

    // Displays items from the selected category.
    private void DisplayFoodItems(
        List<FoodModel> foods)
    {
        for (int i = 0; i < foods.Count; i++)
        {
            FoodModel food = foods[i];

            Console.WriteLine(
                $"{i + 1}. {food.Name} - €{food.Price:F2}");
        }

        Console.WriteLine("0. Back");
    }

    // Allows the customer to order from a category.
    private void ShowCategory(
        string category,
        List<FoodOrderModel> orders)
    {
        List<FoodModel> foods =
            _foodLogic.GetFoodByCategory(category);

        if (foods.Count == 0)
        {
            Console.WriteLine("No items available.");
            return;
        }

        while (true)
        {
            Console.WriteLine($"\n====== {category.ToUpper()} ======");

            DisplayFoodItems(foods);

            int choice = ReadChoice(foods.Count);

            if (choice == 0)
            {
                return;
            }

            FoodModel food = foods[choice - 1];

            int quantity = ReadQuantity();

            if (quantity == 0)
            {
                continue;
            }

            _foodLogic.AddItem(orders, food, quantity);

            Console.WriteLine(
                $"{quantity} x {food.Name} added to your order.");
        }
    }

    // Reads a valid numbered menu choice.
    private int ReadChoice(int numberOfOptions)
    {
        while (true)
        {
            Console.Write("Enter your choice: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                return 0;
            }

            if (int.TryParse(input, out int choice) &&
                choice >= 0 &&
                choice <= numberOfOptions)
            {
                return choice;
            }

            Console.WriteLine("Invalid choice. Try again.");
        }
    }

    // Reads a valid quantity.
    private int ReadQuantity()
    {
        while (true)
        {
            Console.Write("Enter quantity: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                return 0;
            }

            if (int.TryParse(input, out int quantity) &&
                _foodLogic.IsValidQuantity(quantity))
            {
                return quantity;
            }

            Console.WriteLine(
                "Quantity must be a positive whole number.");
        }
    }

    // Retrieves products from both categories.
    private List<FoodModel> GetAllFood()
    {
        return _foodLogic.GetAllFood();
    }

    // Displays the current order and its total price.
    public void ShowOrder(List<FoodOrderModel> orders)
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("\nYour order is empty.");
            return;
        }

        List<FoodModel> foods = GetAllFood();

        Console.WriteLine("\n====== YOUR ORDER ======");

        for (int i = 0; i < orders.Count; i++)
        {
            DisplayOrderItem(orders[i], foods, i + 1);
        }

        double total =
            _foodLogic.CalculateOrderTotal(orders, foods);

        Console.WriteLine("----------------------------");
        Console.WriteLine($"Total: €{total:F2}");
    }

    // Displays one selected order item.
    private void DisplayOrderItem(
        FoodOrderModel order,
        List<FoodModel> foods,
        int number)
    {
        FoodModel? food =
            _foodLogic.GetFoodById(foods, order.FoodId);

        if (food == null)
        {
            throw new ArgumentException("Food item not found.");
        }

        double total = _foodLogic.CalculateItemTotal(
            food.Price, order.Quantity);

        Console.WriteLine(
            $"{number}. {food.Name} x {order.Quantity}" +
            $" (€{food.Price:F2} each) - €{total:F2}");
    }

    // Allows the customer to select an ordered item.
    private FoodOrderModel? SelectOrderItem(
        List<FoodOrderModel> orders)
    {
        ShowOrder(orders);

        if (orders.Count == 0)
        {
            return null;
        }

        Console.WriteLine("0. Back");

        int choice = ReadChoice(orders.Count);

        if (choice == 0)
        {
            return null;
        }

        return orders[choice - 1];
    }

    // Changes the quantity of a selected item.
    private void EditOrder(
        List<FoodOrderModel> orders)
    {
        FoodOrderModel? order = SelectOrderItem(orders);

        if (order == null)
        {
            return;
        }

        int quantity = ReadQuantity();

        if (quantity == 0)
        {
            return;
        }

        _foodLogic.UpdateQuantity(
            orders, order.FoodId, quantity);

        Console.WriteLine("Order updated successfully.");

        ShowOrder(orders);
    }

    // Removes a selected item from the order.
    private void RemoveOrder(
        List<FoodOrderModel> orders)
    {
        FoodOrderModel? order = SelectOrderItem(orders);

        if (order == null)
        {
            return;
        }

        _foodLogic.RemoveItem(orders, order.FoodId);

        Console.WriteLine("Item removed successfully.");

        ShowOrder(orders);
    }
}
