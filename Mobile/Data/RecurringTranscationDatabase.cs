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
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<RecurringTransactionModel>().ToListAsync();
    }
    
    public async Task<RecurringTransactionModel> GetGoalById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<RecurringTransactionModel>().Where(g => g.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveGoal(RecurringTransactionModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(RecurringTransactionModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(RecurringTransactionModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(goal);
    }
}