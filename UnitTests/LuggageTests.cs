namespace UnitTests;

[TestClass]
public sealed class LuggageTests
{
    [DataTestMethod]
    [DataRow(0, true)]
    [DataRow(2, true)]
    [DataRow(10, true)]
    [DataRow(-1, false)]
    [DataRow(11, false)]
    public void CheckBagCount(int bagCount, bool expected)
    {
        LuggageLogic logic = new LuggageLogic();

        bool result = logic.IsValidBagCount(bagCount);

        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow(1, true)]
    [DataRow(15, true)]
    [DataRow(32, true)]
    [DataRow(0, false)]
    [DataRow(-5, false)]
    [DataRow(33, false)]
    public void CheckLuggageWeight(int weight, bool expected)
    {
        LuggageLogic logic = new LuggageLogic();

        bool result = logic.IsValidWeight(weight);

        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow(1, 15.00)]
    [DataRow(10, 15.00)]
    [DataRow(11, 25.00)]
    [DataRow(20, 25.00)]
    [DataRow(21, 40.00)]
    [DataRow(32, 40.00)]
    public void CalculateBagPriceByWeight(int weight, double expectedPrice)
    {
        LuggageLogic logic = new LuggageLogic();

        double price = logic.CalculateBagPrice(weight);

        Assert.AreEqual(expectedPrice, price);
    }

    [TestMethod]
    public void CalculateTotalLuggagePriceForMultipleBags()
    {
        LuggageLogic logic = new LuggageLogic();
        List<LuggageModel> bags = new List<LuggageModel>
        {
            new LuggageModel(0, 0, 8, 15.00),
            new LuggageModel(0, 0, 18, 25.00)
        };

        double total = logic.CalculateTotalLuggagePrice(bags);

        Assert.AreEqual(40.00, total);
    }

    [TestMethod]
    public void CalculateTotalLuggagePriceEmptyListReturnsZero()
    {
        LuggageLogic logic = new LuggageLogic();
        List<LuggageModel> bags = new List<LuggageModel>();

        double total = logic.CalculateTotalLuggagePrice(bags);

        Assert.AreEqual(0.00, total);
    }
}
