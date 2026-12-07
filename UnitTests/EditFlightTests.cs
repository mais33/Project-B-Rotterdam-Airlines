[TestClass]
public sealed class EditFlightTests
{
    [TestMethod]
    [DataRow(-1)]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(14)]
    public void IsValidFlightPrice_InputIsBelow15_ReturnsFalse(int price)
    {
        FlightLogic flightLogic = new();

        bool result = flightLogic.IsValidFlightPrice(price);

        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(15)]
    [DataRow(16)]
    [DataRow(77)]
    [DataRow(124)]
    public void IsValidFlightPrice_InputIsAtleast15_ReturnsTrue(int price)
    {
        FlightLogic flightLogic = new();

        bool result = flightLogic.IsValidFlightPrice(price);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void UpdateArrivalAirport_SameAsDepartureAirport_ReturnsFalse()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 1,
            planeId: 101,
            destinationId: 10,
            startAirportId: 5,
            price: 150.00,
            arrivalDatetime: "12-07-2027 18:00",
            departureDatetime: "12-07-2027 16:00");

        AirportModel chosenAirport = new(5, "Amsterdam", "Schiphol airport");

        bool result = flightLogic.UpdateArrivalAirport(chosenAirport, flight1);

        Assert.IsFalse(result);
        Assert.AreEqual((Int64)10, flight1.DestinationId);
    }

    [TestMethod]
    public void UpdateDepartureAirport_SameAsArrivalAirport_ReturnsFalse()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        AirportModel chosenAirport = new(8, "Amsterdam", "Schiphol airport");

        bool result = flightLogic.UpdateDepartureAirport(chosenAirport, flight1);

        Assert.IsFalse(result);
        Assert.AreEqual((Int64)3, flight1.StartAirportId);
    }

    [TestMethod]
    public void UpdateArrivalAirport_DifferentFromDepartureAirport_ReturnsTrue()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 1,
            planeId: 101,
            destinationId: 10,
            startAirportId: 5,
            price: 150.00,
            arrivalDatetime: "12-07-2027 18:00",
            departureDatetime: "12-07-2027 16:00");

        AirportModel chosenAirport = new(6, "Amsterdam", "Schiphol airport");

        bool result = flightLogic.UpdateArrivalAirport(chosenAirport, flight1);

        Assert.IsTrue(result);
        Assert.AreEqual((Int64)6, flight1.DestinationId);
    }

    [TestMethod]
    public void UpdateDepartureAirport_DifferentFromArrivalAirport_ReturnsTrue()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        AirportModel chosenAirport = new(9, "Amsterdam", "Schiphol airport");

        bool result = flightLogic.UpdateDepartureAirport(chosenAirport, flight1);

        Assert.IsTrue(result);
        Assert.AreEqual((Int64)9, flight1.StartAirportId);
    }

    [TestMethod]
    public void UpdateArrivalDateTime_ArrivalTimeIsBeforeDepartureTime_ReturnsFalse()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        OperationResult result = flightLogic.UpdateArrivalDateTime(flight1, "23-12-2027 14:00");

        Assert.IsFalse(result.Success);
    }

    public void UpdateArrivalDateTime_ArrivalTimeIsAfterDepartureTime_ReturnsTrue()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        OperationResult result = flightLogic.UpdateArrivalDateTime(flight1, "26-12-2027 14:00");

        Assert.IsTrue(result.Success);
        Assert.AreEqual("26-12-2027 14:00", flight1.ArrivalDatetime); // check if update succeeded
    }

    [TestMethod]
    public void UpdateDepartureDateTime_DepartureTimeIsAfterArrivalTime_ReturnsFalse()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        OperationResult result = flightLogic.UpdateDepartureDateTime(flight1, "26-12-2027 14:00");

        Assert.IsFalse(result.Success);
    }

    [TestMethod]
    public void UpdateDepartureDateTime_DepartureTimeIsBeforeArrivalTime_ReturnsTrue()
    {
        FlightLogic flightLogic = new();

        FlightModel flight1 = new(
            id: 42,
            planeId: 202,
            destinationId: 8,
            startAirportId: 3,
            price: 850.00,
            arrivalDatetime: "25-12-2027 06:00",
            departureDatetime: "24-12-2027 14:00");

        OperationResult result = flightLogic.UpdateDepartureDateTime(flight1, "23-12-2027 14:00");

        Assert.IsTrue(result.Success);
        Assert.AreEqual("23-12-2027 14:00", flight1.DepartureDatetime); // check if update succeeded
    }
}