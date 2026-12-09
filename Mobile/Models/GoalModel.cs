using SQLite;

namespace Mobile.Models;

[Table("Goals")]
public class GoalModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public double TargetAmount { get; set; }

    public double CurrentAmount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }

    public int Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int GoalCompletionPercentage()
    {
        if (TargetAmount == 0)
        {
            return 0;
        }

        return (int)(CurrentAmount / TargetAmount * 100);
    }
    
    
}
