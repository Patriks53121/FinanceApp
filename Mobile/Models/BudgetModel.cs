using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Mobile.Models;

[Table("Budgets")]
public class BudgetModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [ForeignKey(typeof(CategoryModel))]
    public int CategoryId { get; set; }

    [ManyToOne]
    public CategoryModel? Category { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Amount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
