using Microsoft.EntityFrameworkCore;
using StandaloneApi.Models;

namespace StandaloneApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}
