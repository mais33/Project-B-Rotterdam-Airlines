using Microsoft.Data.Sqlite;
using Dapper;

namespace UnitTests;

[TestClass]
public sealed class DatabaseTests
{
    [TestMethod]
    public void CreateTables_EmptyDatabase_CreatesAllErdTables()
    {
        string tempDbPath = Path.Combine(Path.GetTempPath(), $"test_airline_{Guid.NewGuid()}.db");

        try
        {
            DatabaseLogic databaseLogic = new DatabaseLogic(tempDbPath);
            databaseLogic.CreateTables();
            databaseLogic.CreateTables();

            using SqliteConnection connection = new SqliteConnection($"Data Source={tempDbPath}");
            List<string> tables = connection.Query<string>(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name != 'sqlite_sequence';"
            ).ToList();

            string[] expectedTables =
            {
                "Account",
                "Airport",
                "Plane",
                "Flight",
                "Seat",
                "Passenger",
                "Reservation",
                "Ticket",
                "Food",
                "FoodOrder",
                "Luggage"
            };

            Assert.AreEqual(expectedTables.Length, tables.Count);

            foreach (string expectedTable in expectedTables)
            {
                CollectionAssert.Contains(tables, expectedTable);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(tempDbPath))
            {
                File.Delete(tempDbPath);
            }
        }
    }
}
