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
        return await _databaseService.Database.Table<GoalModel>().ToListAsync();
    }
    
    public async Task<int> SaveGoal(GoalModel goal)
    {
        return await _databaseService.Database.InsertAsync(goal);
    }

    public async Task<int> UpdateGoal(GoalModel goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        
        return await _databaseService.Database.UpdateAsync(goal);
    }
    
    public async Task<int> DeleteGoal(GoalModel goal)
    {
        return await _databaseService.Database.DeleteAsync(goal);
    }
}