using SQLite;

namespace Mobile.Models;

[Table("RecurringTransactions")]
public class RecurringTransactionModel
{
    
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private int _accountId { get; set; }
    
    private int _categoryId { get; set; }
    
    private double _amount { get; set; }
    
    private string _description { get; set; }
    
    private int _frequency { get; set; }
    
    private DateTime _nextRunAt { get; set; }
    
    private bool _isActive { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
}