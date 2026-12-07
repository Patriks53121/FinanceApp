namespace Mobile.Models;

public class GoalModel
{
    
    private int _id { get; set; }
    
    private string _name { get; set; }
    
    private string _description { get; set; }
    
    private double _targetAmount { get; set; }
    
    private double _currentAmount { get; set; }
    
    private char _currency { get; set; }
    
    private DateTime _deadline { get; set; }
    
    private int _status { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.Now;
    
    private DateTime _updatedAt { get; set; } = DateTime.Now;
    
    private DateTime _deletedAt { get; set; }
    
}