using System.Collections.ObjectModel;
using BasicAPI.Core;

namespace BasicAPI.Entities;

public class Category : IBaseEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Collection<Product>? Products { get; set; }
}