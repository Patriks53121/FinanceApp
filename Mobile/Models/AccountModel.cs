namespace Mobile.Models;

public class AccountModel
{
    private int _id { get; set; }
    
    private string _name { get; set; }
    
    private int _type { get; set; }
    
    private char _currency { get; set; }
    
    private double _balance { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.Now;
    
    private DateTime _updatedAt { get; set; } = DateTime.Now;
    
    private DateTime _deletedAt { get; set; }
    
}