
namespace Mobile.Models;

public class FeedbackModel
{
    private Guid _id = Guid.NewGuid();
    
    private string _username { get; set; }
    
    private string _email { get; set; }
    
    private string description { get; set; }
    
    private int rating { get; set; }
    
    private DateTime _createdAt { get; } = DateTime.UtcNow;

}