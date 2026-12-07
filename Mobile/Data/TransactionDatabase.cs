using Mobile.Models;

namespace Mobile.Data;

public class TransactionDatabase
{
    private readonly DatabaseService _databaseService;

    public TransactionDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }
    
    public async Task<List<TransactionModel>> GetGoals()
    {
        return await _databaseService.Database.Table<TransactionModel>().ToListAsync();
    }
    
    public async Task<int> SaveGoal(TransactionModel goal)
    {
        return await _databaseService.Database.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(TransactionModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        return await _databaseService.Database.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(TransactionModel goal)
    {
        return await _databaseService.Database.DeleteAsync(goal);
    }
}