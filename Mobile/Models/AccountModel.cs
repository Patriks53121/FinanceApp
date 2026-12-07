using SQLite;

namespace Mobile.Models;

[Table("Accounts")]
public class AccountModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Type { get; set; }

    public string Currency { get; set; } = string.Empty;

    public double Balance { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
