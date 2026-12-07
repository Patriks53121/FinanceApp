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
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<AccountModel>().ToListAsync();
    }
    
    public async Task<AccountModel> GetAccountById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<AccountModel>().Where(a => a.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveAccount(AccountModel account)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(account);
    }
    
    public async Task<int> UpdateAccount(AccountModel account)
    {
        account.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(account);
    }
    
    public async Task<int> DeleteAccount(AccountModel account)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(account);
    }
}