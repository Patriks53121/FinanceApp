using Mobile.Models;

namespace Mobile.Data;

public class ChildCategoryDatabase
{
    private readonly DatabaseService _databaseService;
    
    public ChildCategoryDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<ChildCategoryModel>> GetChildCategories()
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<ChildCategoryModel>().ToListAsync();
    }
    
    public async Task<ChildCategoryModel> GetChildCategoryById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<ChildCategoryModel>().Where(c => c.Id == id).FirstOrDefaultAsync();
    }
    
    
    public async Task<int> SaveChildCategory(ChildCategoryModel childCategory)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(childCategory);
    }
    
    public async Task<int> UpdateChildCategory(ChildCategoryModel childCategory)
    {
        childCategory.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(childCategory);
    }
    
    public async Task<int> DeleteChildCategory(ChildCategoryModel childCategory)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(childCategory);
    }
}