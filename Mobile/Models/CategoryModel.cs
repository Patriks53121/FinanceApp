using SQLite;

namespace Mobile.Models;

[Table("Categories")]
public class CategoryModel
{
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private string _name { get; set; }

    private int _type { get; set; }
    
    private string _icon { get; set; }
    
    private string _color { get; set; }
    
    private bool _isDefault { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
    
}