using Mobile.Models;

namespace Mobile.Data;

public class RecurringTranscationDatabase
{
    private readonly DatabaseService _databaseService;

    public RecurringTranscationDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }
    
    public async Task<List<RecurringTransactionModel>> GetGoals()
    {
        return await _databaseService.Database.Table<RecurringTransactionModel>().ToListAsync();
    }
    
    public async Task<int> SaveGoal(RecurringTransactionModel goal)
    {
        return await _databaseService.Database.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(RecurringTransactionModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        return await _databaseService.Database.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(RecurringTransactionModel goal)
    {
        return await _databaseService.Database.DeleteAsync(goal);
    }
}