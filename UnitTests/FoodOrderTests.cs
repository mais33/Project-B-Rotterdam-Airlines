
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

[TestClass]
public class FoodOrderTests
{
    private FoodOrderLogic _logic = null!;
    private List<FoodModel> _foods = null!;
    private List<FoodOrderModel> _orders = null!;

    [TestInitialize]
    public void Setup()
    {
        _logic = new FoodOrderLogic();

        _foods = new List<FoodModel>
        {
            new FoodModel(1, "Sandwich", "Snacks", 4.50),
            new FoodModel(2, "Cola", "Drinks", 3.00),
            new FoodModel(3, "Water", "Drinks", 2.00)
        };

        _orders = new List<FoodOrderModel>();
    }

    // Category, quantity and price validation

    [DataTestMethod]
    [DataRow("Snacks", true)]
    [DataRow("Drinks", true)]
    [DataRow("Meals", false)]
    [DataRow("", false)]
    public void CheckFoodCategory(string category, bool expected)
    {
        Assert.AreEqual(expected, _logic.IsValidCategory(category));
    }

    [DataTestMethod]
    [DataRow(1, true)]
    [DataRow(5, true)]
    [DataRow(int.MaxValue, true)]
    [DataRow(0, false)]
    [DataRow(-1, false)]
    public void CheckQuantity(int quantity, bool expected)
    {
        Assert.AreEqual(expected, _logic.IsValidQuantity(quantity));
    }

    [DataTestMethod]
    [DataRow(4.50, true)]
    [DataRow(0.00, false)]
    [DataRow(-2.00, false)]
    [DataRow(double.NaN, false)]
    [DataRow(double.PositiveInfinity, false)]
    public void CheckFoodPrice(double price, bool expected)
    {
        Assert.AreEqual(expected, _logic.IsValidPrice(price));
    }

    [DataTestMethod]
    [DataRow(4.50, 2, 9.00)]
    [DataRow(3.00, 3, 9.00)]
    public void CalculateItemTotal(double price, int quantity, double expected)
    {
        Assert.AreEqual(expected,
            _logic.CalculateItemTotal(price, quantity), 0.001);
    }

    [DataTestMethod]
    [DataRow(0.00, 1)]
    [DataRow(-2.00, 1)]
    [DataRow(3.00, 0)]
    [DataRow(3.00, -1)]
    [DataRow(double.MaxValue, 2)]
    public void InvalidItemTotalIsRejected(double price, int quantity)
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _logic.CalculateItemTotal(price, quantity));
    }

    // Adding food orders

    [TestMethod]
    public void AddFoodItems()
    {
        _logic.AddItem(_orders, _foods[0], 1);
        _logic.AddItem(_orders, _foods[1], 2);

        Assert.AreEqual(2, _orders.Count);
        Assert.AreEqual(1L, _orders[0].FoodId);
        Assert.AreEqual(2, _orders[1].Quantity);
        Assert.AreEqual(0L, _orders[0].TicketId);
    }

    [TestMethod]
    public void AddingSameItemIncreasesQuantity()
    {
        _logic.AddItem(_orders, _foods[0], 2);
        _logic.AddItem(_orders, _foods[0], 3);

        Assert.AreEqual(1, _orders.Count);
        Assert.AreEqual(5, _orders[0].Quantity);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void AddInvalidQuantityIsRejected(int quantity)
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _logic.AddItem(_orders, _foods[0], quantity));

        Assert.AreEqual(0, _orders.Count);
    }

    [DataTestMethod]
    [DataRow(0, "Snacks", 4.50)]
    [DataRow(1, "Meals", 4.50)]
    [DataRow(1, "Snacks", -2.00)]
    public void InvalidFoodItemIsRejected(int id, string category, double price)
    {
        FoodModel food = new FoodModel(id, "Test item", category, price);

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.AddItem(_orders, food, 1));

        Assert.AreEqual(0, _orders.Count);
    }

    [TestMethod]
    public void QuantityOverflowIsRejected()
    {
        _logic.AddItem(_orders, _foods[0], int.MaxValue);

        Assert.ThrowsException<OverflowException>(() =>
            _logic.AddItem(_orders, _foods[0], 1));

        Assert.AreEqual(int.MaxValue, _orders[0].Quantity);
    }

    // Editing and removing food orders

    [TestMethod]
    public void UpdateFoodQuantity()
    {
        _logic.AddItem(_orders, _foods[1], 5);
        _logic.UpdateQuantity(_orders, 2, 1);

        Assert.AreEqual(1, _orders[0].Quantity);
        Assert.AreEqual(3.00,
            _logic.CalculateOrderTotal(_orders, _foods), 0.001);
    }

    [DataTestMethod]
    [DataRow(2, 0)]
    [DataRow(2, -1)]
    [DataRow(999, 2)]
    public void InvalidUpdateIsRejected(int foodId, int quantity)
    {
        _logic.AddItem(_orders, _foods[1], 3);

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.UpdateQuantity(_orders, foodId, quantity));

        Assert.AreEqual(3, _orders[0].Quantity);
    }

    [TestMethod]
    public void RemoveFoodItem()
    {
        _logic.AddItem(_orders, _foods[0], 1);
        _logic.AddItem(_orders, _foods[1], 2);
        _logic.RemoveItem(_orders, 1);

        Assert.AreEqual(1, _orders.Count);
        Assert.AreEqual(2L, _orders[0].FoodId);
        Assert.AreEqual(6.00,
            _logic.CalculateOrderTotal(_orders, _foods), 0.001);
    }

    [TestMethod]
    public void RemovingNonExistingItemIsRejected()
    {
        _logic.AddItem(_orders, _foods[0], 1);

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.RemoveItem(_orders, 999));

        Assert.AreEqual(1, _orders.Count);
    }

    // Order totals

    [TestMethod]
    public void CalculateFoodOrderTotal()
    {
        _logic.AddItem(_orders, _foods[0], 1);
        _logic.AddItem(_orders, _foods[1], 2);

        Assert.AreEqual(10.50,
            _logic.CalculateOrderTotal(_orders, _foods), 0.001);
    }

    [TestMethod]
    public void EmptyOrderTotalIsZero()
    {
        Assert.AreEqual(0.00,
            _logic.CalculateOrderTotal(_orders, _foods), 0.001);
    }

    [DataTestMethod]
    [DataRow(999, 1)]
    [DataRow(1, 0)]
    [DataRow(1, -1)]
    public void InvalidOrderIsRejected(int foodId, int quantity)
    {
        _orders.Add(new FoodOrderModel(0, 0, foodId, quantity));

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.CalculateOrderTotal(_orders, _foods));
    }

    [TestMethod]
    public void DuplicateOrderEntriesAreRejected()
    {
        _orders.Add(new FoodOrderModel(0, 0, 1, 1));
        _orders.Add(new FoodOrderModel(0, 0, 1, 2));

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.CalculateOrderTotal(_orders, _foods));
    }

    // Passenger and flight orders

    [TestMethod]
    public void PassengerOrdersRemainSeparate()
    {
        List<FoodOrderModel> secondPassenger = new();

        _logic.AddItem(_orders, _foods[1], 2);
        _logic.AddItem(secondPassenger, _foods[1], 1);
        _logic.UpdateQuantity(_orders, 2, 3);

        Assert.AreEqual(3, _orders[0].Quantity);
        Assert.AreEqual(1, secondPassenger[0].Quantity);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(2)]
    public void IncorrectPassengerCountIsRejected(int count)
    {
        List<List<FoodOrderModel>> orders = new() { _orders };

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.ValidatePassengerOrders(orders, count, _foods));
    }

    [TestMethod]
    public void CalculateRoundTripFoodTotals()
    {
        List<FoodOrderModel> returnOrders = new();

        _logic.AddItem(_orders, _foods[0], 2);
        _logic.AddItem(returnOrders, _foods[1], 2);

        var totals = _logic.CalculateReservationFoodTotals(
            new List<List<FoodOrderModel>> { _orders },
            new List<List<FoodOrderModel>> { returnOrders },
            1, true, _foods);

        Assert.AreEqual(9.00, totals.OutboundTotal, 0.001);
        Assert.AreEqual(6.00, totals.ReturnTotal, 0.001);
    }

    [TestMethod]
    public void ReturnOrdersWithoutReturnFlightAreRejected()
    {
        List<List<FoodOrderModel>> returnOrders = new() { _orders };

        Assert.ThrowsException<ArgumentException>(() =>
            _logic.CalculateReservationFoodTotals(
                null, returnOrders, 1, false, _foods));
    }

    // Final reservation price

    [DataTestMethod]
    [DataRow(200.00, 7.50, 207.50)]
    [DataRow(199.98, 7.50, 207.48)]
    [DataRow(100.00, 0.00, 100.00)]
    public void CalculateFinalReservationPrice(
        double reservationPrice, double foodTotal, double expected)
    {
        ReservationLogic logic = new ReservationLogic();

        Assert.AreEqual(expected,
            logic.CalculateFinalReservationPrice(
                reservationPrice, foodTotal), 0.001);
    }
}
