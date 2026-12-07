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
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<BudgetModel>().ToListAsync();
    }
    
    public async Task<BudgetModel> GetBudgetById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<BudgetModel>().Where(b => b.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveBudget(BudgetModel budget)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(budget);
    }
    
    public async Task<int> UpdateBudget(BudgetModel budget)
    {
        budget.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(budget);
    }
    
    public async Task<int> DeleteBudget(BudgetModel budget)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(budget);
    }
}