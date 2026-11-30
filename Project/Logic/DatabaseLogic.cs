public class DatabaseLogic
{
    private readonly DatabaseAccess _databaseAccess;

    public DatabaseLogic()
    {
        _databaseAccess = new DatabaseAccess();
    }

    public DatabaseLogic(string databasePath)
    {
        _databaseAccess = new DatabaseAccess(databasePath);
    }

    public void CreateTables()
    {
        _databaseAccess.CreateTables();
    }
}
