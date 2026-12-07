using Mobile.Models;
using SQLite;

namespace Mobile.Data;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    
    public DatabaseService(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitializeAsync()
    {
        _database.CreateTableAsync<AccountModel>().Wait();
        _database.CreateTableAsync<CategoryModel>().Wait();
        _database.CreateTableAsync<ChildCategoryModel>().Wait();
        _database.CreateTableAsync<TransactionModel>().Wait();
        _database.CreateTableAsync<RecurringTransactionModel>().Wait();
        _database.CreateTableAsync<GoalModel>().Wait();
        _database.CreateTableAsync<BudgetModel>().Wait();
    }

    public SQLiteAsyncConnection Database => _database;
}