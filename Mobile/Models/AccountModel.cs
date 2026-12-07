using SQLite;

namespace Mobile.Models;

[Table("Accounts")]
public class AccountModel
{
    
    [PrimaryKey, AutoIncrement]
    private int _id { get; set; }
    
    private string _name { get; set; }
    
    private int _type { get; set; }
    
    private char _currency { get; set; }
    
    private double _balance { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;
    
    private DateTime _updatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => _updatedAt = value;
    }
    
}