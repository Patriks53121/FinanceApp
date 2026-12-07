using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Mobile.Models;

[Table("RecurringTransactions")]
public class RecurringTransactionModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [ForeignKey(typeof(AccountModel))]
    public int AccountId { get; set; }

    [ManyToOne]
    public AccountModel? Account { get; set; }

    [ForeignKey(typeof(CategoryModel))]
    public int CategoryId { get; set; }

    [ManyToOne]
    public CategoryModel? Category { get; set; }

    public double Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Frequency { get; set; }

    public DateTime NextRunAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
