using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Mobile.Models;

[Table("ChildCategories")]
public class ChildCategoryModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [ForeignKey(typeof(CategoryModel))]
    public int CategoryId { get; set; }

    [ManyToOne]
    public CategoryModel? Category { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
