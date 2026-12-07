using Mobile.Models;
using SQLite;

namespace Mobile.Data;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public DatabaseService(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
    }
    
    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_initialized)
            return _database;

        await _initLock.WaitAsync();
        try
        {
            if (!_initialized)
            {
                await _database.CreateTableAsync<AccountModel>();
                await _database.CreateTableAsync<CategoryModel>();
                await _database.CreateTableAsync<ChildCategoryModel>();
                await _database.CreateTableAsync<TransactionModel>();
                await _database.CreateTableAsync<RecurringTransactionModel>();
                await _database.CreateTableAsync<GoalModel>();
                await _database.CreateTableAsync<BudgetModel>();

                _initialized = true;
            }
        }
        finally
        {
            _initLock.Release();
        }

        return _database;
    }
}
