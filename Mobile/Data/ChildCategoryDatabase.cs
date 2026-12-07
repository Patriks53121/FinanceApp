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
        return await _databaseService.Database.Table<ChildCategoryModel>().ToListAsync();
    }
    
    public async Task<int> SaveChildCategory(ChildCategoryModel childCategory)
    {
        return await _databaseService.Database.InsertAsync(childCategory);
    }
    
    public Task<int> UpdateChildCategory(ChildCategoryModel childCategory)
    {
        childCategory.UpdatedAt = DateTime.UtcNow;
        
        return _databaseService.Database.UpdateAsync(childCategory);
    }
    
    public Task<int> DeleteChildCategory(ChildCategoryModel childCategory)
    {
        return _databaseService.Database.DeleteAsync(childCategory);
    }
}