using Microsoft.Data.Sqlite;

using Dapper;
using SQLitePCL;
using Microsoft.AspNetCore.Identity;

public class AccountsAccess
{
    private readonly SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/database.db");
    private const string Table = "Account";

    public void CreateTable()
    {
        string sql = @"CREATE TABLE IF NOT EXISTS Account (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            first_name TEXT,
            last_name TEXT,
            email TEXT,
            phone_number TEXT,
            role INTEGER,
            is_blocked BOOLEAN,
            password TEXT
        )";
        _connection.Execute(sql);
    }

    public void SeedAccounts()
    {
        int accountCount = _connection.ExecuteScalar<int>("SELECT COUNT(1) FROM Account;");

        if (accountCount == 0)
        {
            string sql = @"
                INSERT INTO Account (first_name, last_name, email, phone_number, role, is_blocked, password) 
                VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Role, @IsBlocked, @Password);";

            var hasher = new PasswordHasher<object>();

            var testAccounts = new[]
            {
                new{
                    FirstName = "Test", 
                    LastName = "Customer", 
                    Email = "customer@test.nl", 
                    PhoneNumber = "0612345678", 
                    Role = 1, 
                    IsBlocked = false, 
                    Password = hasher.HashPassword(null!, "Test1234!")
                    },
                new{
                    FirstName = "Test", 
                    LastName = "Admin", 
                    Email = "admin@test.nl", 
                    PhoneNumber = "0612345678", 
                    Role = 2, 
                    IsBlocked = false, 
                    Password = hasher.HashPassword(null!, "Test1234!")
                    },
                new{
                    FirstName = "Sara", 
                    LastName = "Tester", 
                    Email = "sara@test.nl", 
                    PhoneNumber = "0612345678", 
                    Role = 1, 
                    IsBlocked = false, 
                    Password = hasher.HashPassword(null!, "Test@12345")
                    }
            };

            _connection.Execute(sql, testAccounts);
        }
    }
    
    public void Write(AccountModel account)
    {
        string sql = $@"INSERT INTO {Table} (first_name, last_name, email, phone_number, role, is_blocked, password)
            VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Role, @IsBlocked, @Password)";
        _connection.Execute(sql, account);
    }

    public AccountModel? GetByEmail(string email)
    {
        string sql = $"SELECT * FROM {Table} WHERE email = @Email";
        return _connection.QueryFirstOrDefault<AccountModel>(sql, new { Email = email });
    }


    public void Update(AccountModel account)
    {
        string sql = $@"UPDATE {Table} SET first_name = @FirstName, last_name = @LastName,
            email = @Email, phone_number = @PhoneNumber, role = @Role, is_blocked = @IsBlocked, password = @Password WHERE id = @Id";
        _connection.Execute(sql, account);
    }
    public void UpdatePhoneNumber(AccountModel account)
    {
        string sql = $"UPDATE {Table} SET phone_number = @PhoneNumber WHERE id = @Id";
        _connection.Execute(sql, new{PhoneNumber = account.PhoneNumber, Id = account.Id});
    }

    public void Delete(AccountModel account)
    {
        string sql = $"DELETE FROM {Table} WHERE id = @Id";
        _connection.Execute(sql, new { Id = account.Id });
    }

    public void ClearAccounts()
    {
        string sql = @"DELETE FROM Account;
            DELETE FROM sqlite_sequence WHERE name = 'Account';";
        _connection.Execute(sql);
    }

    public void ClearAccountsExceptAdmin()
    {
        string sql = $@"DELETE FROM {Table} WHERE role != @AdminRole;";
        _connection.Execute(sql, new{ AdminRole = (long)UserRole.Admin });
    }


    public void BlockAccount(AccountModel account)
    {   
        string sql = $"Update {Table} Set is_blocked = 1 WHERE id = @Id";
        _connection.Execute(sql, new { Id = account.Id });
    }

    public void UnblockAccount(AccountModel account)
    {
        string sql = $"Update {Table} Set is_blocked = 0 WHERE id = @Id";
        _connection.Execute(sql, new { Id = account.Id });
    }

    public AccountModel? GetAccountById(Int64 id)
    {
        string sql = $@"SELECT * FROM {Table} WHERE id = @Id";
        return _connection.QueryFirstOrDefault<AccountModel>(sql, new { Id = id });
    }

    public List<AccountModel> GetAllAccounts()
    {
        string sql = $"SELECT * FROM {Table}";
        List<AccountModel> accounts = _connection.Query<AccountModel>(sql).ToList();

        return accounts;
    }


}