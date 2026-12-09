using Mobile.Data;
using Mobile.Models;

namespace Mobile.Services;

public class GoalStatisticService
{
    private readonly List<GoalModel> _goals;
    
    public GoalStatisticService(GoalDatabase goalDatabase)
    {
        _goals = goalDatabase.GetGoals().Result;
    }


    public int GoalAveragePercentage()
    {
        if (_goals.Count == 0) return 0;
        
        var totalPercentage = _goals.Sum(g => g.GoalCompletionPercentage());
        totalPercentage /= _goals.Count;
        
        return totalPercentage;
    }
    
    public int GoalAveragePercentageByPeriod(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate) return 0;
        var goalsInPeriod = _goals.Where(
            g => g.CreatedAt >= startDate && 
                 g.CreatedAt <= endDate && g.Deadline >= endDate)
            .ToList();
        
        if (goalsInPeriod.Count == 0) return 0;
        
        var totalPercentage = goalsInPeriod.Sum(g => g.GoalCompletionPercentage());
        totalPercentage /= goalsInPeriod.Count;
        
        return totalPercentage;
    }
    
    
}