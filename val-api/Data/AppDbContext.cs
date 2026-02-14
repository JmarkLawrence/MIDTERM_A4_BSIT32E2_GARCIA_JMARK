using Microsoft.EntityFrameworkCore;

namespace RandomQuoteApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // Seed some starter categories (IDs must be stable for HasData)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "sweet" },
            new Category { Id = 2, Name = "funny" },
            new Category { Id = 3, Name = "dark" },
            new Category { Id = 4, Name = "sarcastic" }
        );
    }
}
