using SQLite;

using Mobile.Models;

namespace Mobile.Data;

public class AccountDatabase
{
    private readonly DatabaseService _databaseService;
    
    public AccountDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<AccountModel>> GetAccounts()
    {
        return await _databaseService.Database.Table<AccountModel>().ToListAsync();
    }
    
    public async Task<int> SaveAccount(AccountModel account)
    {
        return await _databaseService.Database.InsertAsync(account);
    }
    
    public Task<int> UpdateAccount(AccountModel account)
    {
        account.UpdatedAt = DateTime.UtcNow;
        
        return _databaseService.Database.UpdateAsync(account);
    }
    
    public Task<int> DeleteAccount(AccountModel account)
    {
        return _databaseService.Database.DeleteAsync(account);
    }
}