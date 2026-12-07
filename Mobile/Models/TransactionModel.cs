namespace Mobile.Models;

public class TransactionModel
{
    private int _id { get; set; }
    
    private int _accountId { get; set; }
    
    private int _categoryId { get; set; }
    
    private double _amount { get; set; }
    
    private string _description { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.Now;
    
    private DateTime _updatedAt { get; set; } = DateTime.Now;
    
}