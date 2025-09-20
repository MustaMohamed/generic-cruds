using BasicAPI.Core;

namespace BasicAPI.Entities;

public class Product : IBaseEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Foreign Key
    public int CategoryId { get; set; }
    // Navigation Property for the JOIN
    public Category? Category { get; set; }
}