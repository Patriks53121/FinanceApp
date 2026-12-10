using Mobile.Data;
using Mobile.Models;
using System.Linq;

namespace Mobile.Services;

public class TransactonStatisticService
{
    private readonly List<TransactionModel> _transactions;

    public TransactonStatisticService(TransactionDatabase transactionDatabase)
    {
        _transactions = transactionDatabase.GetGoals().Result;
    }

    public double GetTotalTransactionAmount()
    {
        return _transactions.Sum(t => t.Amount);
    }
    
    public int GetTransactionCount()
    {
        return _transactions.Count;
    }
    
    public double GetTotalTransactionAmountByPeriod(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate) return 0;
        var transactionsInPeriod = _transactions.Where(
            t => t.CreatedAt >= startDate && 
                 t.CreatedAt <= endDate)
            .ToList();
        
        return transactionsInPeriod.Sum(t => t.Amount);
    }
    
    public double GetTotalTransactionAmountByCategory(CategoryModel category)
    {
        var transactionsInCategory = _transactions.Where(
            t => t.Category == category)
            .ToList();
        return transactionsInCategory.Sum(t => t.Amount);
    }
    
    public double GetTotalTransactionAmountByCategoryAndPeriod(CategoryModel category, DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate) return 0;
        var transactionsInCategoryAndPeriod = _transactions.Where(
            t => t.Category == category && 
                 t.CreatedAt >= startDate && 
                 t.CreatedAt <= endDate)
            .ToList();
        
        return transactionsInCategoryAndPeriod.Sum(t => t.Amount);
    }

    public AccountModel GetMostFrequentAccount()
    {
        return _transactions.Where(t => t.Account != null)
            .GroupBy(t => t.Account)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault()!;
    }
    
    public int GetMostFrequentAccountUseCount()
    {
        return _transactions.Where(t => t.Account != null)
            .GroupBy(t => t.Account)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Count())
            .FirstOrDefault()!;
    }
    
    public CategoryModel GetMostFrequentCategory()
    {
        return _transactions.Where(t => t.Category != null)
            .GroupBy(t => t.Category)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault()!;
    }
    
    public int GetMostFrequentCategoryUseCount()
    {
        return _transactions.Where(t => t.Category != null)
            .GroupBy(t => t.Category)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Count())
            .FirstOrDefault()!;
    }

}