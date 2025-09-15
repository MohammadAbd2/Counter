using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Counter> Counters => Set<Counter>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Counter>().ToTable("Counter");
        b.Entity<Counter>().HasData(new Counter
        {
            Id = "main",
            Value = 0,
            CreatedAt = new DateTimeOffset(2025, 01, 01, 0, 0, 0, TimeSpan.Zero)  
        });
    }
}