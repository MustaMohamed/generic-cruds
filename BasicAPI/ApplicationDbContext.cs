using BasicAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace BasicAPI;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}