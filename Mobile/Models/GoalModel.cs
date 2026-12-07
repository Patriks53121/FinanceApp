using SQLite;

namespace Mobile.Models;

[Table("Goals")]
public class GoalModel
{
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private string _name { get; set; }
    
    private string _description { get; set; }
    
    private double _targetAmount { get; set; }
    
    private double _currentAmount { get; set; }
    
    private char _currency { get; set; }
    
    private DateTime _deadline { get; set; }
    
    private int _status { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
    
}