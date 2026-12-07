namespace Mobile.Models;

public class CategoryModel
{
    private int _id { get; set; }
    
    private string _name { get; set; }

    private int _type { get; set; }
    
    private string _icon { get; set; }
    
    private string _color { get; set; }
    
    private bool _isDefault { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.Now;
    
    private DateTime _updatedAt { get; set; } = DateTime.Now;
    
    private DateTime _deletedAt { get; set; }
    
}