using Microsoft.EntityFrameworkCore;
using MovieBrowserApi.Models;

namespace MovieBrowserApi.Data;

public class ApiDbContext(DbContextOptions<ApiDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .Property(m => m.Title)
            .UseCollation("NOCASE");
    }
}