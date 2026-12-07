namespace Mobile.Models;

public class BudgetModel
{
    private int _id { get; set; }
    
    private int _categoryId { get; set; }
    
    private string _name { get; set; }
    
    private double _amount { get; set; }
    
    private DateTime _startDate { get; set; }
    
    private DateTime _endDate { get; set; }
    
    private bool _isActive { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.Now;
    
    private DateTime _updatedAt { get; set; } = DateTime.Now;
    
    private DateTime _deletedAt { get; set; }
    
}