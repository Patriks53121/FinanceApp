using SQLite;

namespace Mobile.Models;

[Table("Categories")]
public class CategoryModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Type { get; set; }

    public string Icon { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
