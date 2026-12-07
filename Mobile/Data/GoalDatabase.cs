using Mobile.Models;

namespace Mobile.Data;

public class GoalDatabase
{
    private readonly DatabaseService _databaseService;

    public GoalDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }
    
    public async Task<List<GoalModel>> GetGoals()
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<GoalModel>().ToListAsync();
    }
    
    public async Task<GoalModel> GetGoalById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<GoalModel>().Where(g => g.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveGoal(GoalModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(GoalModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(GoalModel goal)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(goal);
    }
}