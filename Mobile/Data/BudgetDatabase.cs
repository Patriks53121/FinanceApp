using Mobile.Models;

namespace Mobile.Data;

public class BudgetDatabase
{
    private readonly DatabaseService _databaseService;
    
    public BudgetDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<BudgetModel>> GetBudgets()
    {
        return await _databaseService.Database.Table<BudgetModel>().ToListAsync();
    }
    
    public async Task<int> SaveBudget(BudgetModel budget)
    {
        return await _databaseService.Database.InsertAsync(budget);
    }
    
    public Task<int> UpdateBudget(BudgetModel budget)
    {
        budget.UpdatedAt = DateTime.UtcNow;
        
        return _databaseService.Database.UpdateAsync(budget);
    }
    
    public Task<int> DeleteBudget(BudgetModel budget)
    {
        return _databaseService.Database.DeleteAsync(budget);
    }
}