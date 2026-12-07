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
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<TransactionModel>().ToListAsync();
    }
    
    public async Task<TransactionModel> GetGoalById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<TransactionModel>().Where(g => g.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveGoal(TransactionModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(TransactionModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(TransactionModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(goal);
    }
}