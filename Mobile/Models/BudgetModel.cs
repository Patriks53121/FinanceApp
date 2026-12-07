using SQLite;

namespace Mobile.Models;


[Table("Budgets")]
public class BudgetModel
{
    
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private int _categoryId { get; set; }
    
    private string _name { get; set; }
    
    private double _amount { get; set; }
    
    private DateTime _startDate { get; set; }
    
    private DateTime _endDate { get; set; }
    
    private bool _isActive { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
}