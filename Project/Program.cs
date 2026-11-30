// See https://aka.ms/new-console-template for more information

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

DatabaseLogic databaseLogic = new DatabaseLogic();
databaseLogic.CreateTables();

Menu.Start();

