using Mobile.Models;

namespace Mobile.Data;

public class CategoryDatabase
{
    private readonly DatabaseService _databaseService;
    
    public CategoryDatabase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<CategoryModel>> GetCategories()
    {
        return await _databaseService.Database.Table<CategoryModel>().ToListAsync();
    }
    
    public async Task<int> SaveCategory(CategoryModel category)
    {
        return await _databaseService.Database.InsertAsync(category);
    }
    
    public Task<int> UpdateCategory(CategoryModel category)
    {
        category.UpdatedAt = DateTime.UtcNow;
        
        return _databaseService.Database.UpdateAsync(category);
    }
    
    public Task<int> DeleteCategory(CategoryModel category)
    {
        return _databaseService.Database.DeleteAsync(category);
    }
}