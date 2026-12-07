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
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<CategoryModel>().ToListAsync();
    }
    
    public async Task<CategoryModel> GetCategoryById(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.Table<CategoryModel>().Where(c => c.Id == id).FirstOrDefaultAsync();
    }
    
    public async Task<int> SaveCategory(CategoryModel category)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.InsertAsync(category);
    }
    
    public async Task<int> UpdateCategory(CategoryModel category)
    {
        category.UpdatedAt = DateTime.UtcNow;
        
        var db = await _databaseService.GetConnectionAsync();
        return await db.UpdateAsync(category);
    }
    
    public async Task<int> DeleteCategory(CategoryModel category)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(category);
    }
}