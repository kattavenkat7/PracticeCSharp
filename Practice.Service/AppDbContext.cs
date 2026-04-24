using Microsoft.EntityFrameworkCore;

namespace Practice.Service;

/// <summary>
/// DbContext is the bridge between your C# classes and the database.
/// DbSet<T> represents a table in the database.
/// OnModelCreating lets you configure relationships and constraints using Fluent API.
/// </summary>
public class AppDbContext : DbContext
{
    // Each DbSet becomes a table in the database
    public DbSet<Person> Persons { get; set; }
    public DbSet<Order> Orders { get; set; }

    // Constructor used by dependency injection (Web API etc.)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure Person table
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(p => p.Id);                          // Primary Key
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Age).IsRequired();

            // One Person has many Orders (1-to-many relationship)
            entity.HasMany(p => p.Orders)
                  .WithOne()
                  .HasForeignKey(o => o.PersonId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Order table
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);                          // Primary Key
            entity.Property(o => o.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(o => o.Quantity).IsRequired();
        });
    }
}
