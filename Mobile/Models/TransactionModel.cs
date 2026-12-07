using SQLite;

namespace Mobile.Models;

[Table("Transactions")]
public class TransactionModel
{
    
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private int _accountId { get; set; }
    
    private int _categoryId { get; set; }
    
    private double _amount { get; set; }
    
    private string _description { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
}